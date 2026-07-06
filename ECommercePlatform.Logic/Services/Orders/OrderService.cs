using ECommercePlatform.Core.Contracts.Providers.Payment;
using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Core.Interfaces.Providers;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Logic.Dtos;
using ECommercePlatform.Logic.Enums;
using ECommercePlatform.Logic.Factories.Orders;
using ECommercePlatform.Logic.Helper;
using ECommercePlatform.Logic.Mappers;
using Microsoft.Extensions.Logging;

namespace ECommercePlatform.Logic.Services.Orders;

public sealed class OrderService : IOrderService
{
    private readonly ICheckoutFacade _checkoutFacade;
    private readonly IPendingOrderRepository _pendingOrderRepository;
    private readonly IProductReservationRepository _productReservationRepository;
    private readonly IPaymentFinalizationFacade _paymentFinalizationFacade;
    private readonly IFailedOrderFinalizationsRepository _failedOrderFinalizationsRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IDeliveryProvider _deliveryProvider;
    private readonly ILogger<OrderService> _logger;

    public OrderService(ICheckoutFacade checkoutFacade,
        IPendingOrderRepository pendingOrderRepository,
        IProductReservationRepository productReservationRepository,
        IFailedOrderFinalizationsRepository failedOrderFinalizationsRepository,
        IPaymentFinalizationFacade paymentFinalizationFacade,
        IOrderRepository orderRepository,
        IDeliveryProvider deliveryProvider,
        ILogger<OrderService> logger)
    {
        _checkoutFacade = checkoutFacade;
        _pendingOrderRepository = pendingOrderRepository;
        _productReservationRepository = productReservationRepository;
        _paymentFinalizationFacade = paymentFinalizationFacade;
        _failedOrderFinalizationsRepository = failedOrderFinalizationsRepository;
        _orderRepository = orderRepository;
        _deliveryProvider = deliveryProvider;
        _logger = logger;
    }

    public async Task<ApplicationResultDto<Guid>> FinalizeOrder(PaymentCallbackRequest request, CancellationToken ct)
    {
        await _paymentFinalizationFacade.FinalizePaymentAsync(request, ct);

        return ApplicationResultDto<Guid>.SuccessNoContent();
    }

    public async Task<ApplicationResultDto<CreateCheckoutResponseDto>> CreateCheckout
        (CreateCheckoutRequestDto request , Guid userId ,CancellationToken ct)
    {
        var activeCheckout = await _pendingOrderRepository.GetByUserIdAsync(userId, ct);

        if (activeCheckout is not null)
        {
            return ApplicationResultDto<CreateCheckoutResponseDto>.Failure(
                status: ResultStatus.Conflict,
                ErrorResponseHelper.ToDictionary("Checkout" , "User have active checkout"));
        }

        return await _checkoutFacade.CreateCheckout(request, userId, ct);
    }

    public async Task<ApplicationResultDto<Guid>> CancelCheckout(Guid userId, CancellationToken ct)
    {
        var pending = await _pendingOrderRepository.GetByUserIdAsync(userId, ct);

        if (pending is not null)
        {
            var paymentToken = pending.Payment.PaymentToken;
            var orderId = pending.OrderId;
            
            await _pendingOrderRepository.DeletePendingAsync(userId,paymentToken, ct);

            await _productReservationRepository.DeleteByOrderIdAsync(orderId,ct);
        }
        else
        {
            _logger.LogError("user:{UserId} try cancel checkout but it not found.", userId);
            
            return ApplicationResultDto<Guid>.Failure(
                ResultStatus.NotFound,
                ErrorResponseHelper.ToDictionary("Checkout_not_exist" , "Something went wrong , checkout not exist"));
        }
        _logger.LogInformation("user:{UserId} cansel checkout.", userId);

        return ApplicationResultDto<Guid>.SuccessNoContent();
    }
    
    public async Task<ApplicationResultDto<List<string>>> GetFailedOrderFinalizations(CancellationToken ct)
    {
        var failedOrderFinalizations = await _failedOrderFinalizationsRepository.GetAllJsonAsync(ct);

        _logger.LogInformation("Get all failed order finalizations.");

        return failedOrderFinalizations.Count == 0
            ? ApplicationResultDto<List<string>>.SuccessNoContent()
            : ApplicationResultDto<List<string>>
                .Success(failedOrderFinalizations.ToList(), ResultStatus.SuccessOk);
    }

    public async Task<ApplicationResultDto<string>> GetFailedOrderFinalization(IdDto dto, CancellationToken ct)
    {
        var failedOrderFinalization = await _failedOrderFinalizationsRepository
            .GetByIdJsonAsync(dto.Id, ct);

        if (failedOrderFinalization is null)
        {
            return ApplicationResultDto<string>.Failure(
                ResultStatus.NotFound,
                ErrorResponseHelper.ToDictionary(
                    "FailedOrderFinalization.NotFound",
                    "Failed order finalization was not found."));
        }

        _logger.LogInformation(
            "Get failed order finalization {FailedOrderFinalizationId}.",
            dto.Id);

        return ApplicationResultDto<string>
            .Success(failedOrderFinalization, ResultStatus.SuccessOk);
    }

    public async Task<ApplicationResultDto<Guid>> DeleteFailedOrderFinalization(
        IdDto dto, CancellationToken ct)
    {
        var isDeleted = await _failedOrderFinalizationsRepository.DeleteByIdAsync(dto.Id, ct);

        if (!isDeleted)
        {
            return ApplicationResultDto<Guid>.Failure(
                ResultStatus.NotFound,
                ErrorResponseHelper.ToDictionary(
                    "FailedOrderFinalization.NotFound",
                    "Failed order finalization was not found."));
        }

        _logger.LogInformation(
            "Failed order finalization {FailedOrderFinalizationId} deleted.",
            dto.Id);

        return ApplicationResultDto<Guid>.Success(dto.Id, ResultStatus.SuccessOk);
    }
    
    public async Task<ApplicationResultDto<Guid>> RetryDeliveryConfirmation(
        IdDto dto, CancellationToken ct)
    {
        var order = await _orderRepository.GetByIdAsync(dto.Id, ct);

        if (order is null)
        {
            return ApplicationResultDto<Guid>.Failure(
                ResultStatus.NotFound,
                ErrorResponseHelper.ToDictionary(
                    "Order.NotFound",
                    "Order was not found."));
        }

        if (order.Status != OrderStatus.DeliveryConfirmationPending)
        {
            return ApplicationResultDto<Guid>.Failure(
                ResultStatus.Conflict,
                ErrorResponseHelper.ToDictionary(
                    "Order.InvalidStatus",
                    "Only orders with DeliveryConfirmationPending status can retry delivery confirmation."));
        }

        var deliveryRequest = DeliveryConfirmationRequestFactory.Create(order);

        var deliveryProviderResult = await _deliveryProvider.ConfirmDelivery(deliveryRequest, ct);

        if (deliveryProviderResult.IsFailure)
        {
            _logger.LogError(
                "Delivery confirmation retry failed for order {OrderId}. Error: {Error}",
                order.Id,
                deliveryProviderResult.Error);

            return ApplicationResultDto<Guid>.Failure(
                ResultStatus.ServiceUnavailable,
                ErrorResponseHelper.ToDictionary(
                    "DeliveryConfirmation.Failed",
                    deliveryProviderResult.Error));
        }

        if (!deliveryProviderResult.Value.IsConfirmed)
        {
            var failureMessage = string.IsNullOrWhiteSpace(deliveryProviderResult.Value.FailureMessage)
                ? "Delivery provider did not confirm the order."
                : deliveryProviderResult.Value.FailureMessage;

            _logger.LogWarning(
                "Delivery confirmation retry was rejected for order {OrderId}. FailureCode: {FailureCode}",
                order.Id,
                deliveryProviderResult.Value.FailureCode);

            return ApplicationResultDto<Guid>.Failure(
                ResultStatus.ValidationError,
                ErrorResponseHelper.ToDictionary(
                    "DeliveryConfirmation.Rejected",
                    failureMessage));
        }

        var isUpdated = await _orderRepository.UpdateConfirmationDeliveryAsync(
            order.Id,
            deliveryProviderResult.Value.EstimatedDeliveryDateUtc,
            ct);

        if (!isUpdated)
        {
            _logger.LogCritical(
                "Delivery was confirmed by provider, but order {OrderId} could not be updated from DeliveryConfirmationPending to Paid.",
                order.Id);

            return ApplicationResultDto<Guid>.Failure(
                ResultStatus.ServerError,
                ErrorResponseHelper.ToDictionary(
                    "DeliveryConfirmation.OrderUpdateFailed",
                    "Delivery was confirmed, but the order status could not be updated."));
        }

        _logger.LogInformation(
            "Delivery confirmation retry completed successfully for order {OrderId}.",
            order.Id);

        return ApplicationResultDto<Guid>.SuccessNoContent();
    }
    
    public async Task<ApplicationResultDto<List<UserOrderListDto>>> GetMyOrders(
    Guid userId, CancellationToken ct)
    {
        var orders = await _orderRepository.GetAllByUserIdAsync(userId, ct);

        _logger.LogInformation(
            "Retrieved {OrdersCount} orders for user {UserId}.",
            orders.Count, userId);

        if (orders.Count == 0)
            return ApplicationResultDto<List<UserOrderListDto>>.SuccessNoContent();

        var response = orders
            .Select(ToUserOrderListDto)
            .ToList();

        return ApplicationResultDto<List<UserOrderListDto>>
            .Success(response, ResultStatus.SuccessOk);
    }

    public async Task<ApplicationResultDto<UserOrderDetailsDto>> GetMyOrder(
        IdDto dto, Guid userId, CancellationToken ct)
    {
        var order = await _orderRepository.GetByIdAndUserIdAsync(dto.Id, userId, ct);

        if (order is null)
        {
            return ApplicationResultDto<UserOrderDetailsDto>.Failure(
                ResultStatus.NotFound,
                ErrorResponseHelper.ToDictionary(
                    "Order.NotFound",
                    "Order was not found."));
        }

        _logger.LogInformation(
            "Retrieved order {OrderId} for user {UserId}.",
            dto.Id, userId);

        return ApplicationResultDto<UserOrderDetailsDto>.Success(
            OrderMappings.ToUserOrderDetailsDto(order),
            ResultStatus.SuccessOk); 
    }

    public async Task<ApplicationResultDto<Guid>> ConfirmMyOrderCompleted(
        IdDto dto, Guid userId, CancellationToken ct)
    {
        var order = await _orderRepository.GetByIdAndUserIdAsync(dto.Id, userId, ct);

        if (order is null)
        {
            return ApplicationResultDto<Guid>.Failure(
                ResultStatus.NotFound,
                ErrorResponseHelper.ToDictionary(
                    "Order.NotFound",
                    "Order was not found."));
        }

        if (order.Status != OrderStatus.InDelivery)
        {
            return ApplicationResultDto<Guid>.Failure(
                ResultStatus.Conflict,
                ErrorResponseHelper.ToDictionary(
                    "Order.InvalidStatus",
                    "Only orders with InDelivery status can be confirmed as completed."));
        }

        var isUpdated = await _orderRepository.ConfirmCompletedByUserAsync(
            dto.Id, userId, ct);

        if (!isUpdated)
        {
            _logger.LogWarning(
                "User {UserId} confirmed order {OrderId} as completed, but the status update did not affect any rows.",
                userId, dto.Id);

            return ApplicationResultDto<Guid>.Failure(
                ResultStatus.ServerError,
                ErrorResponseHelper.ToDictionary(
                    "Order.CompletionFailed",
                    "Failed to confirm order"));
        }

        _logger.LogInformation(
            "User {UserId} confirmed order {OrderId} as completed.",
            userId, dto.Id);

        return ApplicationResultDto<Guid>.Success(dto.Id, ResultStatus.SuccessOk);
    }
    
    public async Task<ApplicationResultDto<List<EmployeeActiveOrderDto>>> GetActiveOrdersForEmployee(
    CancellationToken ct)
    {
        var orders = await _orderRepository.GetPaidOrdersAsync(ct);

        _logger.LogInformation("Retrieved {OrdersCount} paid orders for employee processing.", orders.Count);

        if (orders.Count == 0)
            return ApplicationResultDto<List<EmployeeActiveOrderDto>>.SuccessNoContent();

        var response = orders
            .Select(x => x.ToEmployeeActiveOrderDto())
            .ToList();

        return ApplicationResultDto<List<EmployeeActiveOrderDto>>
            .Success(response, ResultStatus.SuccessOk);
    }

    public async Task<ApplicationResultDto<Guid>> StartDelivery(Guid userId, IdDto dto, CancellationToken ct)
    {
        var order = await _orderRepository.GetByIdAsync(dto.Id, ct);

        if (order is null)
        {
            return ApplicationResultDto<Guid>.Failure(
                ResultStatus.NotFound,
                ErrorResponseHelper.ToDictionary(
                    "Order.NotFound",
                    "Order was not found."));
        }

        if (order.Status != OrderStatus.Paid)
        {
            return ApplicationResultDto<Guid>.Failure(
                ResultStatus.Conflict,
                ErrorResponseHelper.ToDictionary(
                    "Order.InvalidStatus",
                    "Only orders with Paid status can be moved to delivery."));
        }

        var isUpdated = await _orderRepository.StartDeliveryAsync(dto.Id, ct);

        if (!isUpdated)
        {
            _logger.LogWarning(
                "Order {OrderId} could not be moved to InDelivery because its status changed before update.",
                dto.Id);

            return ApplicationResultDto<Guid>.Failure(
                ResultStatus.Conflict,
                ErrorResponseHelper.ToDictionary(
                    "Order.StartDeliveryConflict",
                    "Order status was changed before delivery processing was started."));
        }

        _logger.LogInformation("Order {OrderId} moved to InDelivery by user {UserId}", dto.Id, userId);

        return ApplicationResultDto<Guid>.Success(dto.Id, ResultStatus.SuccessOk);
    }

    private static UserOrderListDto ToUserOrderListDto(Order order)
    {
        return new UserOrderListDto(
            Id: order.Id,
            Status: order.Status,
            CreationTime: order.CreationTime,
            EstimatedDeliveryDateUtc: order.DeliveryInfoSnapshot.EstimatedDeliveryDateUtc,
            FinalPrice: order.FinalPrice,
            Currency: order.PaymentSnapshot.Currency);
    }
    
    public async Task<ApplicationResultDto<PagedResponseDto<AdminOrderListDto>>> GetAllOrdersForAdmin(
    AdminOrdersQueryDto dto, CancellationToken ct)
    {
        if (dto.PageNumber < 1)
        {
            return ApplicationResultDto<PagedResponseDto<AdminOrderListDto>>.Failure(
                ResultStatus.ValidationError,
                ErrorResponseHelper.ToDictionary(
                    "Orders.PageNumber.Invalid",
                    "Page number must be greater than zero."));
        }
        
        if (dto.PageSize is < 1 or > 250)
        {
            return ApplicationResultDto<PagedResponseDto<AdminOrderListDto>>.Failure(
                ResultStatus.ValidationError,
                ErrorResponseHelper.ToDictionary(
                    "Orders.PageSize.Invalid",
                    "Page size must be between 1 and 250."));
        }
        
        if (dto is { CreatedFromUtc: not null, CreatedToUtc: not null } && dto.CreatedFromUtc > dto.CreatedToUtc)
        {
            return ApplicationResultDto<PagedResponseDto<AdminOrderListDto>>.Failure(
                ResultStatus.ValidationError,
                ErrorResponseHelper.ToDictionary(
                    "Orders.CreatedRange.Invalid",
                    "CreatedFromUtc cannot be later than CreatedToUtc."));
        }

        if (!Enum.IsDefined(typeof(OrderSortDirection), dto.SortDirection))
        {
            return ApplicationResultDto<PagedResponseDto<AdminOrderListDto>>.Failure(
                ResultStatus.ValidationError,
                ErrorResponseHelper.ToDictionary(
                    "Orders.SortDirection.Invalid",
                    "Order sort direction is invalid."));
        }

        if (dto.Status.HasValue && !Enum.IsDefined(typeof(OrderStatus), dto.Status.Value))
        {
            return ApplicationResultDto<PagedResponseDto<AdminOrderListDto>>.Failure(
                ResultStatus.ValidationError,
                ErrorResponseHelper.ToDictionary(
                    "Orders.Status.Invalid",
                    "Order status is invalid."));
        }

        var (orders, totalCount) = await _orderRepository.GetAllForAdminAsync(
            dto.Status,
            dto.CreatedFromUtc,
            dto.CreatedToUtc,
            dto.SortDirection,
            dto.PageNumber,
            dto.PageSize,
            ct);

        var response = new PagedResponseDto<AdminOrderListDto>(
            Items: orders.Select(x => x.ToAdminOrderListDto()).ToList(),
            TotalCount: totalCount,
            PageNumber: dto.PageNumber,
            PageSize: dto.PageSize);

        _logger.LogInformation(
            "Retrieved {OrdersCount} orders for admin. Total count: {TotalCount}.",
            orders.Count,
            totalCount);

        return ApplicationResultDto<PagedResponseDto<AdminOrderListDto>>
            .Success(response, ResultStatus.SuccessOk);
    }

    public async Task<ApplicationResultDto<AdminOrderDetailsDto>> GetOrderForAdmin(
        IdDto dto, CancellationToken ct)
    {
        var order = await _orderRepository.GetByIdAsync(dto.Id, ct);

        if (order is null)
        {
            return ApplicationResultDto<AdminOrderDetailsDto>.Failure(
                ResultStatus.NotFound,
                ErrorResponseHelper.ToDictionary(
                    "Order.NotFound",
                    "Order was not found."));
        }

        _logger.LogInformation("Retrieved order {OrderId} for admin.", dto.Id);

        return ApplicationResultDto<AdminOrderDetailsDto>.Success(
            order.ToAdminOrderDetailsDto(),
            ResultStatus.SuccessOk);
    }

    public async Task<ApplicationResultDto<Guid>> CancelOrderByAdmin(
        IdDto dto, CancellationToken ct)
    {
        var order = await _orderRepository.GetByIdAsync(dto.Id, ct);

        if (order is null)
        {
            return ApplicationResultDto<Guid>.Failure(
                ResultStatus.NotFound,
                ErrorResponseHelper.ToDictionary(
                    "Order.NotFound",
                    "Order was not found."));
        }

        var canBeCancelled = order.Status is OrderStatus.Validation
            or OrderStatus.Paid
            or OrderStatus.DeliveryConfirmationPending;

        if (!canBeCancelled)
        {
            return ApplicationResultDto<Guid>.Failure(
                ResultStatus.Conflict,
                ErrorResponseHelper.ToDictionary(
                    "Order.InvalidStatus",
                    "Only Validation, Paid, or DeliveryConfirmationPending orders can be cancelled."));
        }

        var isCancelled = await _orderRepository.CancelByAdminAsync(dto.Id, ct);

        if (!isCancelled)
        {
            _logger.LogWarning(
                "Order {OrderId} could not be cancelled because its status changed before update.",
                dto.Id);

            return ApplicationResultDto<Guid>.Failure(
                ResultStatus.Conflict,
                ErrorResponseHelper.ToDictionary(
                    "Order.CancelConflict",
                    "Order status was changed before cancellation was processed."));
        }

        _logger.LogInformation("Order {OrderId} was cancelled by admin.", dto.Id);

        return ApplicationResultDto<Guid>.Success(dto.Id, ResultStatus.SuccessOk);
    }

    public async Task<ApplicationResultDto<int>> CompleteExpiredInDeliveryOrders(
        CancellationToken ct)
    {
        var completedOrdersCount = await _orderRepository
            .CompleteExpiredInDeliveryOrdersAsync(ct);

        _logger.LogInformation(
            "Completed {CompletedOrdersCount} expired InDelivery orders.",
            completedOrdersCount);

        return ApplicationResultDto<int>
            .Success(completedOrdersCount, ResultStatus.SuccessOk);
    }
    
}