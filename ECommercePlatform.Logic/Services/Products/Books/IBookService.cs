using ECommercePlatform.Core.Models;
using ECommercePlatform.Logic.Dtos;

namespace ECommercePlatform.Logic.Services.Products.Books;

public interface IBookService
{
    Task<ApplicationResultDto<Guid>> Create(BookCreateDto dto, CancellationToken ct);
    Task<ApplicationResultDto<BookWithProductDto>> GetById(Guid id, CancellationToken ct);

    Task<ApplicationResultDto<PagedResponseDto<Product>>> GetWithFiltersAsync(
        BookWithProductFiltersDto dto,CancellationToken ct);

    Task<ApplicationResultDto<Guid>> DeleteGenreAsync(Guid bookId, string genre, CancellationToken ct);
    Task<ApplicationResultDto<Guid>> AddGenreAsync(Guid bookId, string genre, CancellationToken ct);
    Task<ApplicationResultDto<Guid>> UpdateAsync(BookUpdateDto dto, CancellationToken ct);
}