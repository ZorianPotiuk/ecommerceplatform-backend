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
    
    public async Task<List<Order>> GetAllByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        var orderEntities = await _context.Orders
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .Include(x => x.ItemSnapshotEntities)
            .OrderByDescending(x => x.CreationTime)
            .ToListAsync(ct);

        return orderEntities
            .Select(x => x.ToDomain())
            .ToList();
    }

    public async Task<Order?> GetByIdAndUserIdAsync(
        Guid id, Guid userId, CancellationToken ct = default)
    {
        var orderEntity = await _context.Orders
            .AsNoTracking()
            .Where(x => x.Id == id && x.UserId == userId)
            .Include(x => x.ItemSnapshotEntities)
            .SingleOrDefaultAsync(ct);

        return orderEntity?.ToDomain();
    }

    public async Task<bool> ConfirmCompletedByUserAsync(
        Guid id, Guid userId, CancellationToken ct = default)
    {
        var updatedRows = await _context.Orders
            .Where(x => x.Id == id
                        && x.UserId == userId
                        && x.Status == OrderStatus.InDelivery)
            .ExecuteUpdateAsync(x => x
                    .SetProperty(order => order.Status, OrderStatus.Completed),
                ct);

        return updatedRows > 0;
    }
    
    public async Task<List<Order>> GetPaidOrdersAsync(CancellationToken ct = default)
    {
        var orderEntities = await _context.Orders
            .AsNoTracking()
            .Where(x => x.Status == OrderStatus.Paid)
            .Include(x => x.ItemSnapshotEntities)
            .OrderBy(x => x.CreationTime)
            .ToListAsync(ct);

        return orderEntities
            .Select(x => x.ToDomain())
            .ToList();
    }

    public async Task<bool> StartDeliveryAsync(Guid id, CancellationToken ct = default)
    {
        var updatedRows = await _context.Orders
            .Where(x => x.Id == id && x.Status == OrderStatus.Paid)
            .ExecuteUpdateAsync(x => x
                    .SetProperty(order => order.Status, OrderStatus.InDelivery),
                ct);

        return updatedRows > 0;
    }
    
    public async Task<(List<Order> Orders, int TotalCount)> GetAllForAdminAsync(
        OrderStatus? status,
        DateTime? createdFromUtc,
        DateTime? createdToUtc,
        OrderSortDirection sortDirection,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default)
    {
        var query = _context.Orders
            .AsNoTracking()
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(x => x.Status == status.Value);

        if (createdFromUtc.HasValue)
            query = query.Where(x => x.CreationTime >= createdFromUtc.Value);

        if (createdToUtc.HasValue)
            query = query.Where(x => x.CreationTime <= createdToUtc.Value);

        var totalCount = await query.CountAsync(ct);

        query = sortDirection == OrderSortDirection.Ascending
            ? query.OrderBy(x => x.CreationTime)
            : query.OrderByDescending(x => x.CreationTime);

        var orderEntities = await query
            .Include(x => x.ItemSnapshotEntities)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var orders = orderEntities
            .Select(x => x.ToDomain())
            .ToList();

        return (orders, totalCount);
    }

    public async Task<bool> CancelByAdminAsync(Guid id, CancellationToken ct = default)
    {
        var updatedRows = await _context.Orders
            .Where(x => x.Id == id
                        && (x.Status == OrderStatus.Validation
                            || x.Status == OrderStatus.Paid
                            || x.Status == OrderStatus.DeliveryConfirmationPending))
            .ExecuteUpdateAsync(x => x
                    .SetProperty(order => order.Status, OrderStatus.Cancelled),
                ct);

        return updatedRows > 0;
    }

    public async Task<int> CompleteExpiredInDeliveryOrdersAsync(CancellationToken ct = default)
    {
        var expirationTime = DateTime.UtcNow.AddDays(-14);

        return await _context.Orders
            .Where(x => x.Status == OrderStatus.InDelivery
                        && x.CreationTime <= expirationTime)
            .ExecuteUpdateAsync(x => x
                    .SetProperty(order => order.Status, OrderStatus.Completed),
                ct);
    }
}