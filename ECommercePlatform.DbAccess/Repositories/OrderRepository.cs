using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Core.Models;
using Microsoft.EntityFrameworkCore;


namespace ECommercePlatform.DbAccess.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly ECommerceStorePostgreDbContext _context;
    
    public OrderRepository(ECommerceStorePostgreDbContext context)
    {
        _context = context;
    }

    public async Task UpdateConfirmationDeliveryAsync(Guid id,DateTime? estimatedDeliveryDateUtc ,CancellationToken ct = default)
    {
        DateOnly? newEstimatedDeliveryDateUtc = null;
            
        if (estimatedDeliveryDateUtc is {} dateTime)
            newEstimatedDeliveryDateUtc = DateOnly.FromDateTime(dateTime);
        
        await _context.Orders.Where(o => o.Id == id)
            .ExecuteUpdateAsync(o => o
                    .SetProperty(x => x.Status, OrderStatus.Paid)
                    .SetProperty(x => x.DeliveryInfoSnapshotEntity.EstimatedDeliveryDateUtc,newEstimatedDeliveryDateUtc),
                ct
            );
    }
    
}