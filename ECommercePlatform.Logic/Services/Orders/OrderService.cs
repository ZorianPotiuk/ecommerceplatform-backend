using ECommercePlatform.Core.Contracts.Providers.Payment;
using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Core.Interfaces.Providers;
using ECommercePlatform.Logic.Dtos;
using ECommercePlatform.Logic.Enums;
using ECommercePlatform.Logic.Factories.Orders;
using ECommercePlatform.Logic.Helper;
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
    
}