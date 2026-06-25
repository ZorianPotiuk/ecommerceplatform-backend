using ECommercePlatform.Core.Filters;
using ECommercePlatform.Core.Models;

namespace ECommercePlatform.Core.Interfaces;

public interface IBookRepository
{
    Task<Guid> CreateAsync(Product product, Book book, CancellationToken ct = default);
    Task UpdateAsync(Book book, CancellationToken ct = default);
    Task<bool> DeleteGenreAsync(Guid bookId, string genre, CancellationToken ct = default);
    Task AddGenreAsync(Guid bookId, string genre, CancellationToken ct = default);
    Task<(Book Book, Product Product)?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<(List<Product> Products, int TotalCount)> GetProductsByFiltersAsync(
        BookFilters bookFilters,ProductFilters productFilters,
        int pageNumber,int pageSize,CancellationToken ct = default);
}