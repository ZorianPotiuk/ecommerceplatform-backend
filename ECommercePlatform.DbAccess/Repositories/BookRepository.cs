using ECommercePlatform.Core.Filters;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Core.Models;
using ECommercePlatform.DbAccess.Entities.Auxiliary;
using ECommercePlatform.DbAccess.Extensions;
using ECommercePlatform.DbAccess.Mappings;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DbAccess.Repositories;

public class BookRepository : IBookRepository
{
    private readonly ECommerceStorePostgreDbContext _context;

    public BookRepository(ECommerceStorePostgreDbContext context)
    {
        _context = context;
    }
    
    public async Task<Guid> CreateAsync(Product product, Book book, CancellationToken ct = default)
    {
        var productEntity = product.ToEntity();
        var bookEntity = book.ToEntity();

        await using var transaction = await _context.Database.BeginTransactionAsync(ct);

        _context.Products.Add(productEntity);
        _context.Books.Add(bookEntity);

        await _context.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        return productEntity.Id;
    }
    
    public async Task UpdateAsync(Book book, CancellationToken ct = default)
    {
        var bookEntity = book.ToEntity();

        await _context.Books
            .Where(b => b.Id == bookEntity.Id)
            .ExecuteUpdateAsync(b => b
                    .SetProperty(x => x.Author, bookEntity.Author)
                    .SetProperty(x => x.Language, bookEntity.Language)
                    .SetProperty(x => x.PublicationYear, bookEntity.PublicationYear)
                    .SetProperty(x => x.Publisher, bookEntity.Publisher)
                    .SetProperty(x => x.Pages, bookEntity.Pages)
                    .SetProperty(x => x.PrimaryIsbn, bookEntity.PrimaryIsbn)
                    .SetProperty(x => x.SecondaryIsbn, bookEntity.SecondaryIsbn)
                    .SetProperty(x => x.TranslationPublisher, bookEntity.TranslationPublisher)
                    .SetProperty(x => x.OriginalLanguage, bookEntity.OriginalLanguage)
                    .SetProperty(x => x.CreationYear, bookEntity.CreationYear),
                ct);
    }
    
    public async Task<bool> DeleteGenreAsync(Guid bookId, string genre, CancellationToken ct = default)
    {
        var affectedRows = await _context.Set<BookGenreEntity>()
            .Where(g => g.BookId == bookId && g.Genre == genre)
            .ExecuteDeleteAsync(ct);

        return affectedRows > 0;
    }
    
    public async Task AddGenreAsync(Guid bookId, string genre, CancellationToken ct = default)
    {
        var genreEntity = new BookGenreEntity
        {
            BookId = bookId,
            Genre = genre
        };

        _context.Set<BookGenreEntity>().Add(genreEntity);

        await _context.SaveChangesAsync(ct);
    }
    
    public async Task<(Book Book, Product Product)?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var bookEntity = await _context.Books
            .AsNoTracking()
            .Include(b => b.ProductEntity)
            .Include(b => b.GenresEntity)
            .SingleOrDefaultAsync(b => b.Id == id, ct);

        return bookEntity is null ? 
            null : 
            (bookEntity.ToDomain(), bookEntity.ProductEntity.ToDomain());
    }
    
    public async Task<List<(Book Book, Product Product)>> GetAllByFiltersAsync( 
        BookFilters bookFilters , ProductFilters productFilters, CancellationToken ct = default)
    {
        var filteredBooks =  _context.Books
            .AsNoTracking()
            .Include(b => b.GenresEntity)
            .ApplyFilters(bookFilters);

        var filteredProducts = filteredBooks
                .Select(b => b.ProductEntity)
                .ApplyProductFilters(productFilters);
        
        var result = await filteredBooks
            .Join(
                filteredProducts,
                b => b.Id,
                p => p.Id,
                (b, p) => new { b, p })
            .ToListAsync(ct);
        
        return result
            .Select(x => (x.b.ToDomain(), x.p.ToDomain()))
            .ToList();
    }
    
    public async Task<List<Product>> GetProductsByFiltersAsync(
        BookFilters bookFilters, ProductFilters productFilters, CancellationToken ct = default)
    {
        var productEntities = await _context.Books
            .AsNoTracking()
            .Include(b => b.GenresEntity)
            .ApplyFilters(bookFilters)
            .Select(b => b.ProductEntity)
            .ApplyProductFilters(productFilters)
            .ToListAsync(ct);

        return productEntities
            .Select(p => p.ToDomain())
            .ToList();
    }
}