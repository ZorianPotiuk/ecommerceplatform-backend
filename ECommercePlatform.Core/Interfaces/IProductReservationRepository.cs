using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Models;


namespace ECommercePlatform.Core.Interfaces;

public interface IProductReservationRepository
{
    Task CreateAsync(IReadOnlyCollection<ItemSnapshot> snapshots,CancellationToken ct = default);

    Task<Dictionary<Guid, int>> GetActiveByProductIdsAsync(
        IReadOnlyCollection<Guid> productIds, CancellationToken ct = default);

    Task DeleteByOrderIdAsync(Guid orderId, CancellationToken ct = default);

    Task<int> DeleteExpiredAsync(CancellationToken ct = default);
}