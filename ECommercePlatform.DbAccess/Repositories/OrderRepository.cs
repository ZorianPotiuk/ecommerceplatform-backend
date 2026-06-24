using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Core.Models;
using ECommercePlatform.DbAccess.Mappings;
using Microsoft.EntityFrameworkCore;


namespace ECommercePlatform.DbAccess.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly ECommerceStorePostgreDbContext _context;
    
    public OrderRepository(ECommerceStorePostgreDbContext context)
    {
        _context = context;
    }

    public async Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var orderEntity = await _context.Orders
            .AsNoTracking()
            .Include(x => x.ItemSnapshotEntities)
            .SingleOrDefaultAsync(x => x.Id == id, ct);

        return orderEntity?.ToDomain();
    }

    public async Task<bool> UpdateConfirmationDeliveryAsync(
        Guid id, DateTime? estimatedDeliveryDateUtc, CancellationToken ct = default)
    {
        DateOnly? newEstimatedDeliveryDateUtc = null;

        if (estimatedDeliveryDateUtc is {} dateTime)
            newEstimatedDeliveryDateUtc = DateOnly.FromDateTime(dateTime);

        var updatedRows = await _context.Orders
            .Where(x => x.Id == id && x.Status == OrderStatus.DeliveryConfirmationPending)
            .ExecuteUpdateAsync(x => x
                    .SetProperty(order => order.Status, OrderStatus.Paid)
                    .SetProperty(
                        order => order.DeliveryInfoSnapshotEntity.EstimatedDeliveryDateUtc,
                        newEstimatedDeliveryDateUtc),
                ct);

        return updatedRows > 0;
    }
}