using System.Collections.Immutable;
using System.Globalization;
using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Contracts.Providers.Delivery;
using ECommercePlatform.Core.Contracts.Providers.Payment;
using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Core.Interfaces.Providers;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.PersistenceModels.PendingOrders;
using ECommercePlatform.Core.Results;
using ECommercePlatform.Core.ValueObjects;
using ECommercePlatform.Logic.Dtos;
using ECommercePlatform.Logic.Enums;
using ECommercePlatform.Logic.Factories;
using ECommercePlatform.Logic.Helper;
using Microsoft.Extensions.Logging;


namespace ECommercePlatform.Logic.Services.Orders;

internal sealed class CheckoutFacade : ICheckoutFacade
{
    private readonly IProductRepository _productRepository;
    private readonly IProductReservationRepository _productReservationRepository;
    private readonly IPendingOrderRepository _pendingOrderRepository;
    private readonly IPaymentProvider _paymentProvider;
    private readonly IDeliveryProvider _deliveryProvider;
    private readonly ILogger<CheckoutFacade> _logger;

    private const string Currency = "PLN";
    
    public CheckoutFacade(
        IProductRepository productRepository, IProductReservationRepository productReservationRepository,
        IPendingOrderRepository pendingOrderRepository, IPaymentProvider paymentProvider,
        IDeliveryProvider deliveryProvider, ILogger<CheckoutFacade> logger)
    {
        _productRepository = productRepository;
        _productReservationRepository = productReservationRepository;
        _pendingOrderRepository = pendingOrderRepository;
        _paymentProvider = paymentProvider;
        _deliveryProvider = deliveryProvider;
        _logger = logger;
    }

    public async Task<ApplicationResultDto<CreateCheckoutResponseDto>> CreateCheckout(
        CreateCheckoutRequestDto request , Guid userId , CancellationToken ct)
    {
        _logger.LogInformation("user:{UserId} Checkout creation started.", userId);
        //base validation 
        var requestErrorList = ValidateRequest(request);

        if (requestErrorList.Any)
        {
            _logger.LogWarning(
                "user:{UserId} Checkout request validation failed. Errors count: {ErrorsCount}",
                userId,requestErrorList.Items.Count);
            
            return ApplicationResultDto<CreateCheckoutResponseDto>.Failure(
                status: ResultStatus.ValidationError,
                ErrorResponseHelper.ToDictionary(requestErrorList.Items));
        }

        // delivery part
        var userPhoneNumberResult = PhoneNumber.Create(request.Delivery.RecipientPhone);
        
        if (userPhoneNumberResult.IsFailure)
            return ApplicationResultDto<CreateCheckoutResponseDto>.Failure(
                status: ResultStatus.ValidationError,
                ErrorResponseHelper.ToDictionary([userPhoneNumberResult.Error]));

        var userPhoneNumber = userPhoneNumberResult.Value!;

        TryCreateDeliveryPoint( request.Delivery,out var pickupPointCode, out var address , out var failure);

        if (failure is not null) 
            return failure;
        
        var deliveryRequest = CreateDeliveryRequest(request,userPhoneNumber,address, pickupPointCode);

        var deliveryResponse = await _deliveryProvider.EstimateDeliveryPrice(deliveryRequest, ct);

        if (deliveryResponse.IsFailure)
        {
            _logger.LogError(
                "user:{UserId} Delivery price estimation failed.",
                userId);
            
            return ApplicationResultDto<CreateCheckoutResponseDto>.Failure(
                status: ResultStatus.ServiceUnavailable,
                ErrorResponseHelper.ToDictionary("delivery_service", "unviable"));
        }

        var deliveryInfo = deliveryResponse.Value!;
        
        _logger.LogInformation(
            "user:{UserId} Delivery price estimated. Delivery method: {DeliveryMethod}, Delivery price: {DeliveryPrice}",
            userId , request.Delivery.DeliveryMethod, deliveryInfo.DeliveryPrice);
        
        // items check 
        var items = request.Items;
        var itemsDictionary = items
            .GroupBy(i => i.ProductId)
            .ToDictionary(g => g.Key, g => g.Sum(i => i.Quantity));
        var productIds = itemsDictionary.Keys.ToImmutableHashSet();
        var products = await _productRepository.GetAllByIdsAsync(productIds, ct);
        
        if (products.Count != productIds.Count)
        {
           var notExistProducts = FindNoExistProduct(products, productIds);
         
           _logger.LogWarning(
               "user:{UserId} Checkout contains unavailable product identifiers." +
               " Requested unique products: {RequestedProductsCount}, Loaded products: {LoadedProductsCount}",
               userId,productIds.Count,products.Count);
           
           return ApplicationResultDto<CreateCheckoutResponseDto>.Failure(
               status: ResultStatus.NotFound,
               ErrorResponseHelper.ToDictionary("checkout.items.not_found",notExistProducts));
        }
        
        // stock check 
        var stockResult = await CheckStocks(products, productIds, itemsDictionary ,ct);

        if (stockResult.IsFailure)
        {
            _logger.LogWarning(
                "user:{UserId} Checkout stock validation failed. Unavailable products: {UnavailableProducts}",
                userId, stockResult.Error);
            
            return ApplicationResultDto<CreateCheckoutResponseDto>.Failure(
                status: ResultStatus.Conflict,
                ErrorResponseHelper.ToDictionary("checkout.products.not_enough_stock", stockResult.Error));
        }

        _logger.LogInformation(
            "user:{UserId} Product availability validated. Unique products: {ProductsCount}",
            userId,productIds.Count);
        
        // order check 
        var orderId = Guid.NewGuid();
        
        var finalPrice = ComputeFinalPrice(products,itemsDictionary, deliveryInfo.DeliveryPrice);

        DateOnly? estimatedDeliveryDateUtc = null;

        if (deliveryInfo.EstimatedDeliveryDateUtc is { } dateTime)
            estimatedDeliveryDateUtc = DateOnly.FromDateTime(dateTime);
        
        var deliverySnapshotResult = DeliveryInfoSnapshot.Create(
            deliveryMethod : request.Delivery.DeliveryMethod,
            recipientName: request.Delivery.RecipientName,
            recipientPhoneNumber: userPhoneNumber,
            deliveryPrice: deliveryInfo.DeliveryPrice,
            estimatedDeliveryDateUtc: estimatedDeliveryDateUtc ,
            address: address, 
            pickupPointCode : pickupPointCode
            );

        if (deliverySnapshotResult.IsFailure)
        {
            _logger.LogError(
                "user:{UserId} Checkout failed to create delivery snapshot.", userId);
            
            return ApplicationResultDto<CreateCheckoutResponseDto>.Failure(
                status: ResultStatus.ValidationError,
                ErrorResponseHelper.ToDictionary(deliverySnapshotResult.Error));
        }

        var snapshotsResult = CreateSnapshots(products,itemsDictionary,orderId);
        
        if (snapshotsResult.IsFailure)
            return ApplicationResultDto<CreateCheckoutResponseDto>.Failure(
                status: ResultStatus.ValidationError,
                ErrorResponseHelper.ToDictionary(snapshotsResult.Error));
        
        var orderValidationErrorList = Order.ValidateConsistencyBeforePay(
            id:orderId,
            userId:userId,
            itemsSnapshots: snapshotsResult.Value,
            finalPrice:finalPrice,
            creationTime: DateTime.UtcNow,
            status:OrderStatus.Validation,
            deliverySnapshot: deliverySnapshotResult.Value);

        if (orderValidationErrorList.Any)
        {
            _logger.LogError(
                "user:{UserId} Checkout failed pre-payment order consistency validation. Order id: {OrderId}, Errors count: {ErrorsCount}",
                userId, orderId, orderValidationErrorList.Items.Count);
            
            return ApplicationResultDto<CreateCheckoutResponseDto>.Failure(
                status: ResultStatus.ValidationError,
                ErrorResponseHelper.ToDictionary(orderValidationErrorList.Items));
        }

        // payment call 
        var paymentRequest = new CreatePaymentSessionRequest(
            finalPrice.ToString(CultureInfo.InvariantCulture), Currency, TimeSpan.FromMinutes(10));

        var paymentResponseResult = await _paymentProvider.CreatePaymentSessionAsync(paymentRequest, ct);

        if (paymentResponseResult.IsFailure)
        {
            _logger.LogError(
                "user:{UserId} Payment session creation failed. Order id: {OrderId}",
                userId, orderId);
            
            return ApplicationResultDto<CreateCheckoutResponseDto>.Failure(
                status: ResultStatus.ServiceUnavailable,
                ErrorResponseHelper.ToDictionary("payment_service", "unviable"));
        }

        var paymentResponse = paymentResponseResult.Value!;
        
        _logger.LogInformation(
            "user:{UserId} Payment session created. Order id: {OrderId}",
            userId, orderId);
        
        //save PendingOrder 

        var pendingOrder = CreatePendingOrder(
            orderId,userId,finalPrice,paymentResponse,snapshotsResult.Value,deliverySnapshotResult.Value);

        var redisSetResult = await _pendingOrderRepository.SetPendingAsync(pendingOrder, ct);

        if (redisSetResult.IsFailure)
        {
            _logger.LogError(
                "user:{UserId} Failed to save pending checkout state to Redis. Order id: {OrderId}",
                userId, orderId);
            
            return ApplicationResultDto<CreateCheckoutResponseDto>.Failure(
                status: ResultStatus.ServiceUnavailable,
                ErrorResponseHelper.ToDictionary("Database", "unviable"));
        }

        //save reservations 
        try
        {
            await _productReservationRepository.CreateAsync(snapshotsResult.Value, ct);
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "user:{UserId} Failed to create PostgreSQL product reservations. Order id: {OrderId}. Redis cleanup will be attempted.",
                userId, orderId);

            await TryDeletePendingOrder(pendingOrder, userId, orderId, ct);

            
            return ApplicationResultDto<CreateCheckoutResponseDto>.Failure(
                status: ResultStatus.ServiceUnavailable,
                ErrorResponseHelper.ToDictionary("Database" , "unviable"));
        }
        
        // response 
        
        var checkoutResponse = new CreateCheckoutResponseDto
        {
           PaymentUrl = paymentResponse.PaymentUrl,
           FinalPrice = finalPrice,
           DeliveryPrice = deliveryResponse.Value.DeliveryPrice,
           Currency = Currency
        };
        
        _logger.LogInformation(
            "user:{UserId} Checkout created successfully. Order id: {OrderId}, Final price: {FinalPrice}, Currency: {Currency}",
            userId, orderId, finalPrice, Currency);

        return ApplicationResultDto<CreateCheckoutResponseDto>.Success
            (checkoutResponse,ResultStatus.SuccessCreated);
    }
    
    private async Task TryDeletePendingOrder(PendingOrderJson pendingOrder, Guid userId, Guid orderId, CancellationToken ct)
    {
        try
        {
            await _pendingOrderRepository.DeletePendingAsync(pendingOrder.UserId, pendingOrder.Payment.PaymentToken, ct);
        }
        catch (Exception cleanupException)
        {
            _logger.LogCritical(
                cleanupException,
                "user:{UserId} Checkout is inconsistent. Product reservations were not created and Redis pending state cleanup failed. Order id: {OrderId}",
                userId, orderId);
        }
    }

    private PendingOrderJson CreatePendingOrder
        (Guid orderId, Guid userId, decimal finalPrice, CreatePaymentSessionResponse paymentResponse,
            ItemSnapshot[] itemSnapshots, DeliveryInfoSnapshot deliveryInfoSnapshot)
    {
        var payment = new PendingOrderPaymentJson
        {
            PaymentProvider = PaymentProvider.FakeProvider,
            PaymentToken = paymentResponse.PaymentToken,
            PaymentUrl = paymentResponse.PaymentUrl,
            Currency = Currency
        };

        PendingOrderAddressJson? address = null;

        if (deliveryInfoSnapshot.Address is not null)
        {
            address = new PendingOrderAddressJson
            {
                Country = deliveryInfoSnapshot.Address.Country,
                City = deliveryInfoSnapshot.Address.City,
                Street = deliveryInfoSnapshot.Address.Street,
                PostalCode = deliveryInfoSnapshot.Address.PostalCode.Value,
                Region = deliveryInfoSnapshot.Address.Region,
                Apartment = deliveryInfoSnapshot.Address.Apartment,
                AdditionalInfo = deliveryInfoSnapshot.Address.AdditionalInfo
            };
        }

        var delivery = new PendingOrderDeliveryJson
        {
            DeliveryMethod = deliveryInfoSnapshot.DeliveryMethod,
            RecipientName = deliveryInfoSnapshot.RecipientName,
            RecipientPhoneNumber = deliveryInfoSnapshot.RecipientPhoneNumber.Value,
            DeliveryPrice = deliveryInfoSnapshot.DeliveryPrice,
            EstimatedDeliveryDateUtc = deliveryInfoSnapshot.EstimatedDeliveryDateUtc,
            Address = address,
            PickupPointCode = deliveryInfoSnapshot.PickupPointCode?.Value
        };
        
        
        var pendingOrderJson = new PendingOrderJson
        {
            OrderId = orderId,
            UserId = userId,
            Payment = payment,
            Items = CreatePendingOrderItems(itemSnapshots),
            Delivery = delivery,
            FinalPrice = finalPrice
            
        };
        
        return pendingOrderJson;
    }

    private PendingOrderItemJson[] CreatePendingOrderItems(ItemSnapshot[] itemSnapshots)
    {
        return itemSnapshots.Select(i
            => new PendingOrderItemJson
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity
            }
        ).ToArray();
    }

    private Result<ItemSnapshot[], IReadOnlyList<Error>> CreateSnapshots(
        List<Product> products, Dictionary<Guid, int> itemsDictionary, Guid orderId)
    {
        var results = products
            .Select(p => ItemSnapshot.Create(orderId, p, itemsDictionary[p.Id]))
            .ToList();

        var errors = results.Where(r => r.IsFailure).SelectMany(r => r.Error).ToArray();

        return errors.Length == 0
            ? Result.Success<ItemSnapshot[], IReadOnlyList<Error>>(results.Select(r => r.Value).ToArray())
            : Result.Failure<ItemSnapshot[], IReadOnlyList<Error>>(errors);
    }

    private decimal ComputeFinalPrice(List<Product> products, Dictionary<Guid, int> itemsDictionary, decimal deliveryPrice)
    {
        var productsAmount = products.Sum(p => p.Price * itemsDictionary[p.Id]);

        return productsAmount + deliveryPrice;
    }


    private static DeliveryPriceEstimateRequest CreateDeliveryRequest(
        CreateCheckoutRequestDto request, PhoneNumber recipientPhone,
        Address? address, PickupPointCode? pickupPointCode)
    {
        return new DeliveryPriceEstimateRequest(
            DeliveryMethod: request.Delivery.DeliveryMethod.ToString(),
            RecipientName: request.Delivery.RecipientName,
            RecipientPhone: recipientPhone.Value,
            Country: address?.Country,
            City: address?.City,
            Region: address?.Region,
            PostalCode: address?.PostalCode.Value,
            Building: address?.Street,
            Apartment: address?.Apartment,
            AdditionalInfo: address?.AdditionalInfo,
            PickupPointCode: pickupPointCode?.Value);
    }
    
    private static void TryCreateDeliveryPoint(
        CheckoutDeliveryDto requestDelivery, out PickupPointCode? pickupPointCode,
        out Address? address, out ApplicationResultDto<CreateCheckoutResponseDto>? failureResult)
    {
        pickupPointCode = null;
        address = null;
        failureResult = null;

        if (requestDelivery.Address is not null)
        {
            var addressResult = AddressFactory.Create(requestDelivery.Address);

            if (addressResult.IsFailure)
            {
                failureResult = ApplicationResultDto<CreateCheckoutResponseDto>.Failure(
                    status: ResultStatus.ValidationError,
                    ErrorResponseHelper.ToDictionary(addressResult.Error));

                return;
            }

            address = addressResult.Value;
        }

        if (requestDelivery.PickupPointCode is not null)
        {
            var pickupPointCodeResult = PickupPointCode.Create(requestDelivery.PickupPointCode);

            if (pickupPointCodeResult.IsFailure)
            {
                failureResult = ApplicationResultDto<CreateCheckoutResponseDto>.Failure(
                    status: ResultStatus.ValidationError,
                    ErrorResponseHelper.ToDictionary([pickupPointCodeResult.Error]));

                return;
            }

            pickupPointCode = pickupPointCodeResult.Value;
        }
    }
    
    private async Task<Result> CheckStocks(
        List<Product> products, ImmutableHashSet<Guid> productIds ,  
        Dictionary<Guid,int> itemsDictionary , CancellationToken ct)
    {
        var unavailableProducts = new List<string>();
        var reservations = await _productReservationRepository.GetActiveByProductIdsAsync(productIds,ct);
        
        foreach (var product in products)
        {
            var reserved = reservations.GetValueOrDefault(product.Id, 0);
            
            if (((product.Stocks - reserved) - itemsDictionary[product.Id]) < 0 )
                unavailableProducts.Add(product.Name);
        }

        return unavailableProducts.Count == 0
            ? Result.Success()
            : Result.Failure(string.Join(", ", unavailableProducts));
    }

    private static string FindNoExistProduct(List<Product> products, ImmutableHashSet<Guid> productIds)
    {
        var notExistProduct = new HashSet<Guid>(productIds);

        foreach (var product in products)
        {
            notExistProduct.Remove(product.Id);
        }
        return notExistProduct.Count == 0
            ? "something went wrong , distinct between collections not found"
            : string.Join(", ", notExistProduct);
      }


    private static ErrorList ValidateRequest(CreateCheckoutRequestDto request)
    {
        var errors = new ErrorList();

        if (request is null)
        {
            errors.Add(new Error(Code: "checkout.request.empty", Message: "checkout request is required"));
            return errors;
        }

        if (request.Items is null || request.Items.Count == 0)
            errors.Add(new Error(Code: "checkout.items.empty", Message: "checkout must contain at least one item"));

        if (request.Items is not null)
        {
            var emptyIdItemsCount = request.Items.Count(item => item.ProductId == Guid.Empty);

            if (emptyIdItemsCount > 0)
                errors.Add(new Error(
                    Code: "checkout.items.empty_product_id",
                    Message: $"checkout contains items without product id, items without product id count: {emptyIdItemsCount}"));
            
            var invalidQuantityItemsCount = request.Items.Count(item => item.Quantity <= 0);

            if (invalidQuantityItemsCount > 0)
                errors.Add(new Error(
                    Code: "checkout.items.invalid_quantity",
                    Message: $"checkout contains items with invalid quantity, invalid items count: {invalidQuantityItemsCount}"));
        }

        if (request.Delivery is null)
        {
            errors.Add(new Error(Code: "checkout.delivery.empty", Message: "delivery is required"));
            return errors;
        }

        if (!Enum.IsDefined(request.Delivery.DeliveryMethod))
            errors.Add(new Error(
                Code: "checkout.delivery.invalid_method",
                Message: "delivery method is invalid"));

        if (request.Delivery.Address is null && request.Delivery.PickupPointCode is null)
            errors.Add(new Error(Code: "checkout.delivery.empty_destination", 
                Message: "delivery must contain address or pickup point"));

        if (request.Delivery.Address is not null && request.Delivery.PickupPointCode is not null)
            errors.Add(new Error(
                Code: "checkout.delivery.destination_conflict",
                Message: "delivery conflict: address and pickup point are set together"));
        
        if (request.Delivery is { DeliveryMethod: DeliveryMethod.Courier, Address: null })
            errors.Add(new Error(
                Code: "checkout.delivery.delivery_method_conflict",
                Message: "delivery method conflict: address is required for courier delivery"));
        
        if (request.Delivery.DeliveryMethod != DeliveryMethod.Courier && request.Delivery.PickupPointCode is null)
            errors.Add(new Error(
                Code: "checkout.delivery.delivery_method_conflict",
                Message: "delivery method conflict: pickup point code is required for parcel locker and post office pickup delivery"));
        return errors;
    }
    
}