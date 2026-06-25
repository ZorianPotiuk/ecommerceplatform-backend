using ECommercePlatform.Core.Filters;
using ECommercePlatform.Core.Models;

namespace ECommercePlatform.Core.Interfaces;

public interface IProductRepository
{
    Task<(List<Product> Products, int TotalCount)> GetAllAsync(
        int pageNumber, int pageSize, CancellationToken ct = default);

    Task<(List<Product> Products, int TotalCount)> GetAllByNameAsync(
        string name, int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<(List<Product> Products, int TotalCount)> GetAllByFiltersAsync(
        ProductFilters filters, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    
    Task<Guid> CreateAsync(Product product, CancellationToken cancellationToken = default);

    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    
    Task<List<Product>> GetAllByIdsAsync(IReadOnlyCollection<Guid> productIds, CancellationToken ct = default);
    
    Task UpdateAsync(Product product, CancellationToken cancellationToken = default);
    
    Task<bool> UpdateImageUrlAsync(Guid productId, string imageUrl, CancellationToken cancellationToken = default);
    
    Task<bool> UpdateStocksAsync(Guid productId, int stocks, CancellationToken cancellationToken = default);
    
    Task<bool> DeleteAsync(Guid productId, CancellationToken cancellationToken = default);
    
}