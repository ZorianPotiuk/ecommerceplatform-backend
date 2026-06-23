using ECommercePlatform.Core.Contracts.Providers.Payment;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Logic.Dtos;
using ECommercePlatform.Logic.Enums;
using ECommercePlatform.Logic.Helper;
using Microsoft.Extensions.Logging;

namespace ECommercePlatform.Logic.Services.Orders;

public sealed class OrderService : IOrderService
{
    private readonly ICheckoutFacade _checkoutFacade;
    private readonly IPendingOrderRepository _pendingOrderRepository;
    private readonly IProductReservationRepository _productReservationRepository;
    private readonly IPaymentFinalizationFacade _paymentFinalizationFacade;
    private readonly ILogger<OrderService> _logger;

    public OrderService(ICheckoutFacade checkoutFacade , IPendingOrderRepository pendingOrderRepository,
        IProductReservationRepository productReservationRepository,
        IPaymentFinalizationFacade paymentFinalizationFacade , ILogger<OrderService> logger)
    {
        _checkoutFacade = checkoutFacade;
        _pendingOrderRepository = pendingOrderRepository;
        _productReservationRepository = productReservationRepository;
        _paymentFinalizationFacade = paymentFinalizationFacade;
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
    
    
}