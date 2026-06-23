using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.DbAccess.Entities.Main;

namespace ECommercePlatform.DbAccess.Repositories;

public class FailedOrderFinalizationsRepository : IFailedOrderFinalizationsRepository
{
    private readonly ECommerceStorePostgreDbContext _context;

    public FailedOrderFinalizationsRepository(ECommerceStorePostgreDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        string pendingOrderJson, string failureDetailsJson, CancellationToken ct = default)
    {
        var entity = new FailedOrderFinalizationEntity
        {
            Id = Guid.NewGuid(),
            PendingOrderJson = pendingOrderJson,
            FailureDetailsJson = failureDetailsJson
        };

        _context.FailedOrderFinalizations.Add(entity);

        await _context.SaveChangesAsync(ct);
    }

}