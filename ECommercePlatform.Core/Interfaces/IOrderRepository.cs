using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Models;

namespace ECommercePlatform.Core.Interfaces;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<bool> UpdateConfirmationDeliveryAsync(
        Guid id, DateTime? estimatedDeliveryDateUtc, CancellationToken ct = default);
    
    Task<List<Order>> GetAllByUserIdAsync(Guid userId, CancellationToken ct = default);

    Task<Order?> GetByIdAndUserIdAsync(Guid id, Guid userId, CancellationToken ct = default);

    Task<bool> ConfirmCompletedByUserAsync(
        Guid id, Guid userId, CancellationToken ct = default);
    
    Task<List<Order>> GetPaidOrdersAsync(CancellationToken ct = default);

    Task<bool> StartDeliveryAsync(Guid id, CancellationToken ct = default);
    
    Task<(List<Order> Orders, int TotalCount)> GetAllForAdminAsync(
        OrderStatus? status,
        DateTime? createdFromUtc,
        DateTime? createdToUtc,
        OrderSortDirection sortDirection,
        int pageNumber,
        int pageSize, CancellationToken ct = default);

    Task<bool> CancelByAdminAsync(Guid id, CancellationToken ct = default);

    Task<int> CompleteExpiredInDeliveryOrdersAsync(CancellationToken ct = default);
}