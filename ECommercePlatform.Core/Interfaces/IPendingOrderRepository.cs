using CSharpFunctionalExtensions;
using ECommercePlatform.Core.PersistenceModels.PendingOrders;

namespace ECommercePlatform.Core.Interfaces;

public interface IPendingOrderRepository
{
    Task<PendingOrderJson?> GetByUserIdAsync(Guid userId , CancellationToken ct);
    Task<PendingOrderJson?> GetByPaymentTokenAsync(string paymentToken , CancellationToken ct);
    Task<Result> SetPendingAsync(PendingOrderJson pendingOrder , CancellationToken ct);
    Task<Result> DeletePendingAsync(Guid userId , string paymentToken, CancellationToken ct);
}