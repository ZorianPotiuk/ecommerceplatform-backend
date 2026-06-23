namespace ECommercePlatform.Core.Interfaces;

public interface IOrderRepository
{
    Task UpdateConfirmationDeliveryAsync(Guid id,DateTime? estimatedDeliveryDateUtc ,CancellationToken ct = default);
}