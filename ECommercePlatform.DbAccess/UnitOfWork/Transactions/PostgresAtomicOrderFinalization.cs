using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Core.Models;
using ECommercePlatform.DbAccess.Mappings;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DbAccess.UnitOfWork.Transactions;

internal sealed class PostgresAtomicOrderFinalization : IAtomicOrderFinalization
{
    private readonly PostgresUnitOfWork _unitOfWork;

    public PostgresAtomicOrderFinalization(PostgresUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    
    public Task<Result> FinalizeOrderAsync(Order order, CancellationToken ct = default)
    {
        return _unitOfWork.ExecuteAtomicallyAsync( async  (db,token ) =>
        {
            AddOrderWithItemSnapshots(order,db);
            await DecreaseStocksAsync(order, db, token);
            
            return Result.Success();
        }, ct);
    }

    private void  AddOrderWithItemSnapshots(Order order, ECommerceStorePostgreDbContext dbContext)
    {
        dbContext.Orders
            .Add(order.ToEntity());
    }
    
    private async Task DecreaseStocksAsync(Order order, ECommerceStorePostgreDbContext dbContext, CancellationToken ct)
    {
        var quantities = order.ItemsSnapshots
            .ToDictionary(i => i.ProductId, i => i.Quantity);
        
        var products = await dbContext.Products
            .Where(p => quantities.Keys.Contains(p.Id))
            .ToListAsync(ct);

        if (products.Count != quantities.Count)
            throw new InvalidOperationException("One or more products from order snapshots were not found.");

        foreach (var product in products)
            product.Stocks -= quantities[product.Id];
    }
}