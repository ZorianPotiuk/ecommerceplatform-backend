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
        var products = await _context.Products
            .AsNoTracking()
            .Where(p => EF.Functions.ILike(p.Name, $"%{name}%"))
            .ToListAsync(cancellationToken);

        return products.Select(p => p.ToDomain()).ToList();
    }
    
    public async Task<List<Product>> GetAllByFiltersAsync(ProductFilters filters, CancellationToken cancellationToken = default)
    {
        var products = await _context.Products
            .AsNoTracking()
            .ApplyFilters(filters)
            .ToListAsync(cancellationToken);

        return products.Select(p => p.ToDomain()).ToList();
    }
}