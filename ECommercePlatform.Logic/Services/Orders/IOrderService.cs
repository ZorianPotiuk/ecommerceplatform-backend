using ECommercePlatform.Core.Contracts.Providers.Payment;
using ECommercePlatform.Logic.Dtos;
using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Interfaces.Providers;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Logic.Factories.Orders;

namespace ECommercePlatform.Logic.Services.Orders;

public interface IOrderService
{
    Task<ApplicationResultDto<Guid>> FinalizeOrder(PaymentCallbackRequest request, CancellationToken ct);
   
    Task<ApplicationResultDto<CreateCheckoutResponseDto>> CreateCheckout(
        CreateCheckoutRequestDto request, Guid userId, CancellationToken ct);

    Task<ApplicationResultDto<Guid>> CancelCheckout(Guid userId ,CancellationToken ct);
    
    Task<ApplicationResultDto<List<string>>> GetFailedOrderFinalizations(CancellationToken ct);

    Task<ApplicationResultDto<string>> GetFailedOrderFinalization(
        IdDto dto, CancellationToken ct);

    Task<ApplicationResultDto<Guid>> DeleteFailedOrderFinalization(
        IdDto dto, CancellationToken ct);
    
    Task<ApplicationResultDto<Guid>> RetryDeliveryConfirmation(
        IdDto dto, CancellationToken ct);    
    
    Task<ApplicationResultDto<List<UserOrderListDto>>> GetMyOrders(
        Guid userId, CancellationToken ct);

    Task<ApplicationResultDto<UserOrderDetailsDto>> GetMyOrder(
        IdDto dto, Guid userId, CancellationToken ct);

    Task<ApplicationResultDto<Guid>> ConfirmMyOrderCompleted(
        IdDto dto, Guid userId, CancellationToken ct);
    
    Task<ApplicationResultDto<List<EmployeeActiveOrderDto>>> GetActiveOrdersForEmployee(
        CancellationToken ct);

    Task<ApplicationResultDto<Guid>> StartDelivery( Guid userId , IdDto dto, CancellationToken ct);
    
    Task<ApplicationResultDto<PagedResponseDto<AdminOrderListDto>>> GetAllOrdersForAdmin(
        AdminOrdersQueryDto dto, CancellationToken ct);

    Task<ApplicationResultDto<AdminOrderDetailsDto>> GetOrderForAdmin(
        IdDto dto, CancellationToken ct);

    Task<ApplicationResultDto<Guid>> CancelOrderByAdmin(
        IdDto dto, CancellationToken ct);

    Task<ApplicationResultDto<int>> CompleteExpiredInDeliveryOrders(
        CancellationToken ct);
}