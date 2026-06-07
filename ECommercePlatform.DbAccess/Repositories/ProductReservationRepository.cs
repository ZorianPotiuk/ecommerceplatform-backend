using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Core.Models;
using ECommercePlatform.DbAccess.Entities.Main;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DbAccess.Repositories;

public class ProductReservationRepository : IProductReservationRepository 
{
    private readonly ECommerceStorePostgreDbContext _context;

    private readonly TimeSpan _reservationTtl = TimeSpan.FromMinutes(15);
    
    public ProductReservationRepository(ECommerceStorePostgreDbContext context)
    {
        _context = context;
    }
    
    public async Task<Result> CreateAsync(IReadOnlyCollection<ItemSnapshot> snapshots, CancellationToken ct = default)
    {
        var expireTime = DateTime.UtcNow.Add(_reservationTtl);

        ProductReservationEntity[] entities = snapshots.Select(i => new ProductReservationEntity
            {
                Id = Guid.NewGuid(),
                OrderId = i.OrderId,
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                ExpiresAtUtc = expireTime
            }).ToArray();

        _context.ProductReservations.AddRange(entities);
        
        await _context.SaveChangesAsync(ct);
        
        return Result.Success();
    }

    public async Task<Dictionary<Guid, int>> GetActiveByProductIdsAsync(
        IReadOnlyCollection<Guid> productIds, CancellationToken ct = default)
    {
        var timeNow = DateTime.UtcNow;

        return await _context.ProductReservations
            .AsNoTracking()
            .Where(pr => productIds.Contains(pr.ProductId) && pr.ExpiresAtUtc > timeNow)
            .GroupBy(pr => pr.ProductId)
            .ToDictionaryAsync(g => g.Key, g => g.Sum(pr => pr.Quantity), ct);
    }

    public async Task<Result> DeleteByOrderIdAsync(Guid orderId, CancellationToken ct = default)
    {
        await _context.ProductReservations
            .Where(pr => pr.OrderId == orderId)
            .ExecuteDeleteAsync(ct);

        return Result.Success();
    }

    public async Task<int> DeleteExpiredAsync(CancellationToken ct = default)
    {
        var timeNow = DateTime.UtcNow;
 
        return await _context.ProductReservations
            .Where(pr => pr.ExpiresAtUtc <= timeNow)
            .ExecuteDeleteAsync(ct);
    }
}