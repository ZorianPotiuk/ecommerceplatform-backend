using System.Text.Json;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.DbAccess.Entities.Main;
using Microsoft.EntityFrameworkCore;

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
    
    public async Task<IReadOnlyList<string>> GetAllJsonAsync(CancellationToken ct = default)
    {
        var records = await _context.FailedOrderFinalizations
            .AsNoTracking()
            .Select(x => new
            {
                x.Id,
                x.PendingOrderJson,
                x.FailureDetailsJson
            })
            .ToListAsync(ct);

        return records
            .Select(x => BuildRecoveryJson(x.Id, x.PendingOrderJson, x.FailureDetailsJson))
            .ToArray();
    }

    public async Task<string?> GetByIdJsonAsync(Guid id, CancellationToken ct = default)
    {
        var record = await _context.FailedOrderFinalizations
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new
            {
                x.Id,
                x.PendingOrderJson,
                x.FailureDetailsJson
            })
            .FirstOrDefaultAsync(ct);

        return record is null
            ? null
            : BuildRecoveryJson(record.Id, record.PendingOrderJson, record.FailureDetailsJson);
    }

    public async Task<bool> DeleteByIdAsync(Guid id, CancellationToken ct = default)
    {
        var deletedRows = await _context.FailedOrderFinalizations
            .Where(x => x.Id == id)
            .ExecuteDeleteAsync(ct);

        return deletedRows > 0;
    }

    private static string BuildRecoveryJson(
        Guid id, string pendingOrderJson, string failureDetailsJson)
    {
        using var pendingOrderDocument = JsonDocument.Parse(pendingOrderJson);
        using var failureDetailsDocument = JsonDocument.Parse(failureDetailsJson);

        return JsonSerializer.Serialize(new
        {
            id,
            pendingOrder = pendingOrderDocument.RootElement.Clone(),
            failureDetails = failureDetailsDocument.RootElement.Clone()
        });
    }

}