using System.Text.Json;
using ECommercePlatform.Core.Contracts.Providers.Delivery;
using ECommercePlatform.Core.Contracts.Providers.Payment;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Core.Interfaces.Providers;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.PersistenceModels.PendingOrders;
using ECommercePlatform.Core.Results;
using ECommercePlatform.Logic.Factories.Orders;
using Microsoft.Extensions.Logging;

namespace ECommercePlatform.Logic.Services.Orders;

internal sealed class PaymentFinalizationFacade : IPaymentFinalizationFacade
{
    private readonly IProductReservationRepository _productReservationRepository;
    private readonly IAtomicOrderFinalization _orderFinalization;
    private readonly IOrderRepository _orderRepository;
    private readonly IPendingOrderRepository _pendingOrderRepository;
    private readonly IDeliveryProvider _deliveryProvider;
    private readonly IItemsRehydrationService _itemsRehydrationService;
    private readonly IFailedOrderFinalizationsRepository _failedOrderFinalizationsRepository;
    private readonly ILogger<PaymentFinalizationFacade> _logger;

    public PaymentFinalizationFacade(
        IProductReservationRepository productReservationRepository,IPendingOrderRepository pendingOrderRepository,
        IDeliveryProvider deliveryProvider,IItemsRehydrationService itemsRehydrationService,
        IAtomicOrderFinalization orderFinalization , IOrderRepository orderRepository,
        IFailedOrderFinalizationsRepository failedOrderFinalizationsRepository,
        ILogger<PaymentFinalizationFacade> logger)
    {
        _productReservationRepository = productReservationRepository;
        _pendingOrderRepository = pendingOrderRepository;
        _deliveryProvider = deliveryProvider;
        _itemsRehydrationService = itemsRehydrationService;
        _orderFinalization = orderFinalization;
        _orderRepository = orderRepository;
        _failedOrderFinalizationsRepository = failedOrderFinalizationsRepository;
        _logger = logger;
    }

    public async Task FinalizePaymentAsync( PaymentCallbackRequest request, CancellationToken ct)
    {
        _logger.LogInformation("Finalization started");

        var isRequestValid = IsRequestValid(request);
        
        bool isOrderWritten = false;
        var errors = new ErrorList();
        Exception? exception = null;
        PendingOrderJson? pendingOrder = null;
        
        try
        {
            if (!string.IsNullOrWhiteSpace(request?.PaymentToken))
                pendingOrder = await _pendingOrderRepository.GetByPaymentTokenAsync(request.PaymentToken, ct);
            
            if (!isRequestValid)
            {
                errors.Add(new Error(
                    Code: "payment_finalization.callback.invalid",
                    Message: "Payment callback contains invalid data."));

                return;
            }
            
            if (pendingOrder is null)
            {
                _logger.LogCritical(
                    "Callback was received from the payment provider, but no 'pending order' was found for this callback");
                return;
            }
            
            _logger.LogInformation("order:{orderId} , taken", pendingOrder.OrderId);
        
        
            var itemsSnapshots = _itemsRehydrationService.RehydrateFromJson(pendingOrder);

            var deliveryInfoResult = DeliveryInfoSnapshotFactory.Create(pendingOrder.Delivery);

            var paymentInfoResult = PaymentInfoSnapshotFactory.Create(request);
            
            if (deliveryInfoResult.IsFailure)
                errors.AddRange(deliveryInfoResult.Error);

            if (paymentInfoResult.IsFailure)
                errors.AddRange(paymentInfoResult.Error);

            if (errors.Any) 
                return;

            var orderResult = OrderFactory.Create(
                pendingOrder: pendingOrder,
                deliverySnapshot: deliveryInfoResult.Value,
                paymentSnapshot: paymentInfoResult.Value,
                snapshots: itemsSnapshots
            );

            if (orderResult.IsFailure)
            {
                errors.AddRange(orderResult.Error);
                
                return;
            }
            
            _logger.LogInformation("order:{orderId} , build successful", pendingOrder.OrderId);
            
            var finalizeResult = await _orderFinalization.FinalizeOrderAsync(orderResult.Value, ct);

            if (finalizeResult.IsFailure)
            {
                errors.Add(new Error(
                    Code: "payment_finalization.order_write.failed",
                    Message: finalizeResult.Error));

                return;
            }    
            
            isOrderWritten = true;
            
            _logger.LogInformation("order:{orderId} , written successful", pendingOrder.OrderId);
            
            var deliveryRequest = CreateDeliveryRequest(orderResult.Value);

            var deliveryProviderResponse = await _deliveryProvider.ConfirmDelivery(deliveryRequest, ct);

            if (deliveryProviderResponse.IsFailure)
            {
                _logger.LogCritical(deliveryProviderResponse.Error);
            }
            else if (!deliveryProviderResponse.Value.IsConfirmed)
            {
                _logger.LogError(deliveryProviderResponse.Value.FailureMessage +
                                 "|Failure code:" + deliveryProviderResponse.Value.FailureCode);
            }
            else
            {
                await _orderRepository.UpdateConfirmationDeliveryAsync
                    (orderResult.Value.Id, deliveryProviderResponse.Value.EstimatedDeliveryDateUtc, ct);    
                
                _logger.LogInformation("order:{orderId} , delivery confirmed", pendingOrder.OrderId);
            }

            await _productReservationRepository.DeleteByOrderIdAsync(orderResult.Value.Id, ct);
            
            _logger.LogInformation("order:{orderId} , reservations deleted", pendingOrder.OrderId);

            await _pendingOrderRepository.DeletePendingAsync(pendingOrder.UserId, pendingOrder.Payment.PaymentToken, ct);
            
            _logger.LogInformation("order:{orderId} , pending deleted", pendingOrder.OrderId);
        }
        catch (Exception ex)
        {
            exception = ex;

            _logger.LogCritical(
                ex,
                "Unexpected exception occurred during payment finalization.");
        }
        finally
        {
            if (!isOrderWritten)
            {
                await WriteFailedOrderFinalizationsAsync(
                    pendingOrder,
                    request,
                    errors,
                    exception,
                    ct);

                _logger.LogCritical("Order was not finalized.");
            }
        }
    }

    private bool IsRequestValid(PaymentCallbackRequest request)
    {
        bool isValid = true;

        if (request is null)
        {
            isValid = false;
        }
        else
        {
            if (string.IsNullOrWhiteSpace(request.PaymentToken))
                isValid = false;

            if (string.IsNullOrWhiteSpace(request.TransactionId))
                isValid = false;

            if (request.PaidAtUtc == default || request.PaidAtUtc.Kind != DateTimeKind.Utc)
                isValid = false;

            if (string.IsNullOrWhiteSpace(request.PaymentProvider))
                isValid = false;

            if (string.IsNullOrWhiteSpace(request.Currency))
                isValid = false;
        }

        if (!isValid)
        {
            _logger.LogCritical(
                "Payment callback passed HMAC validation but contains invalid data. Payment finalization will not be started.");
        }

        return isValid;
    }

    private static DeliveryConfirmationRequest CreateDeliveryRequest(Order order)
    {
        return new DeliveryConfirmationRequest(
            OrderId:order.Id,
            DeliveryMethod: order.DeliveryInfoSnapshot.DeliveryMethod.ToString(),
            RecipientName: order.DeliveryInfoSnapshot.RecipientName,
            RecipientPhone: order.DeliveryInfoSnapshot.RecipientPhoneNumber.Value,
            Country: order.DeliveryInfoSnapshot.Address?.Country,
            City: order.DeliveryInfoSnapshot.Address?.City,
            Region: order.DeliveryInfoSnapshot.Address?.Region,
            PostalCode: order.DeliveryInfoSnapshot.Address?.PostalCode.Value,
            Building: order.DeliveryInfoSnapshot.Address?.Street,
            Apartment: order.DeliveryInfoSnapshot.Address?.Apartment,
            AdditionalInfo: order.DeliveryInfoSnapshot.Address?.AdditionalInfo,
            PickupPointCode: order.DeliveryInfoSnapshot.PickupPointCode?.Value,
            DeliveryProviderReference: "ECommercePlatform");
    }
    
    private async Task WriteFailedOrderFinalizationsAsync(
        PendingOrderJson? pendingOrder, PaymentCallbackRequest request,
        ErrorList? errors, Exception? exception, CancellationToken ct)
    {
        try
        {
            var pendingOrderJson = pendingOrder is not null ?
                JsonSerializer.Serialize(pendingOrder)
                : JsonSerializer.Serialize( 
                    new {Info = "Pending order could not be loaded for the payment callback."});

            var failureDetailsJson = JsonSerializer.Serialize(new
            {
                CallbackRequest = request,
                Errors = errors?.Items ?? Array.Empty<Error>(),
                Exception = exception?.ToString(),
                OccurredAtUtc = DateTime.UtcNow
            });

            await _failedOrderFinalizationsRepository.AddAsync(
                pendingOrderJson,
                failureDetailsJson,
                ct);
        }
        catch (Exception ex)
        {
            _logger.LogCritical(
                ex,
                "Failed to write FailedOrderFinalization record. OrderId: {OrderId}",
                pendingOrder?.OrderId);
        }
    }
}