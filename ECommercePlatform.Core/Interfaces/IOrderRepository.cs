using ECommercePlatform.Core.Models;

namespace ECommercePlatform.Core.Interfaces;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<bool> UpdateConfirmationDeliveryAsync(
        Guid id, DateTime? estimatedDeliveryDateUtc, CancellationToken ct = default);
    
}