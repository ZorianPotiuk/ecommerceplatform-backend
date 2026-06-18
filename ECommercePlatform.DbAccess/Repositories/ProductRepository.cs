using ECommercePlatform.Core.Filters;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Core.Models;
using ECommercePlatform.DbAccess.Extensions;
using ECommercePlatform.DbAccess.Mappings;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DbAccess.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ECommerceStorePostgreDbContext _context;

    public ProductRepository(ECommerceStorePostgreDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var products = await _context.Products
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return products.Select(p => p.ToDomain()).ToList();
    }

    public async Task<Guid> CreateAsync(Product product, CancellationToken cancellationToken = default)
    {
        var productEntity = product.ToEntity();
        
        _context.Products.Add(productEntity);
        
        await _context.SaveChangesAsync(cancellationToken);
        
        return productEntity.Id;
    }
    
    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await _context.Products
            .AsNoTracking()
            .SingleOrDefaultAsync(p => p.Id == id, cancellationToken);

        return product?.ToDomain();
    }
    
    public async Task<List<Product>> GetAllByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var products =  _context.Products
            .AsNoTracking()
            .Where(p => EF.Functions.ILike(p.Name, $"%{name}%"));
          //  .ToListAsync(cancellationToken);

        return await products.Select(p => p.ToDomain()).ToListAsync(cancellationToken);
    }
    
    public async Task<List<Product>> GetAllByFiltersAsync(ProductFilters filters, CancellationToken cancellationToken = default)
    {
        var products = await _context.Products
            .AsNoTracking()
            .ApplyProductFilters(filters)
            .ToListAsync(cancellationToken);

        return products.Select(p => p.ToDomain()).ToList();
    }
    
    public async Task<List<Product>> GetAllByIdsAsync(
        IReadOnlyCollection<Guid> productIds, CancellationToken ct = default)
    {
        var products = await _context.Products
            .AsNoTracking()
            .Where(product => productIds.Contains(product.Id))
            .ToListAsync(ct);

        return products.Select(product => product.ToDomain()).ToList();
    }
    
    public async Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        var productEntity = product.ToEntity();

        await _context.Products
            .Where(p => p.Id == productEntity.Id)
            .ExecuteUpdateAsync(p => p
                    .SetProperty(x => x.Name, productEntity.Name)
                    .SetProperty(x => x.Description, productEntity.Description)
                    .SetProperty(x => x.ProductCategory, productEntity.ProductCategory)
                    .SetProperty(x => x.Price, productEntity.Price)
                    .SetProperty(x => x.WeightGrams, productEntity.WeightGrams)
                    .SetProperty(x => x.DimensionsMillimetersEntity, productEntity.DimensionsMillimetersEntity),
                cancellationToken);
    }
    
    public async Task<bool> UpdateImageUrlAsync(Guid productId, string? imageUrl, CancellationToken cancellationToken = default)
    {
        var affectedRows = await _context.Products
            .Where(p => p.Id == productId)
            .ExecuteUpdateAsync(p => p
                    .SetProperty(x => x.ImageUrl, imageUrl),
                cancellationToken);

        return affectedRows > 0;
    }
    
    public async Task<bool> UpdateStocksAsync(Guid productId, int stocks, CancellationToken cancellationToken = default)
    {
        var affectedRows = await _context.Products
            .Where(p => p.Id == productId)
            .ExecuteUpdateAsync(p => p
                    .SetProperty(x => x.Stocks, stocks),
                cancellationToken);

        return affectedRows > 0;
    }

    public async Task<bool> DeleteAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        try
        {
            var affectedRows = await _context.Products
                .Where(p => p.Id == productId)
                .ExecuteDeleteAsync(cancellationToken);

            return affectedRows > 0;
        }
        catch
        {
            return false;
        }
    }
}