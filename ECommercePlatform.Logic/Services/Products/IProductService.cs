using ECommercePlatform.Core.Models;
using ECommercePlatform.Logic.Dtos;

namespace ECommercePlatform.Logic.Services.Products;

public interface IProductService
{
    Task<ApplicationResultDto<PagedResponseDto<Product>>> GetAll(int pageNumber,int pageSize,CancellationToken ct);

    Task<ApplicationResultDto<Product>> GetById(Guid id, CancellationToken ct);

    Task<ApplicationResultDto<Guid>> Create(ProductCreateDto productCreateDto, CancellationToken ct);
    
    Task<ApplicationResultDto<PagedResponseDto<Product>>> GetAllByFilters(ProductFiltersDto request, CancellationToken ct);

    Task<ApplicationResultDto<PagedResponseDto<Product>>> GetByName(NameDto request, CancellationToken ct);
    
    Task<ApplicationResultDto<Guid>> UpdateAsync(ProductUpdateDto productUpdateDto, CancellationToken ct);
    
    Task<ApplicationResultDto<Guid>> UpdateStocksAsync(ProductUpdateStocksDto dto, CancellationToken ct);

    Task<ApplicationResultDto<Guid>> DeleteImageAsync(IdDto dto, CancellationToken ct);

    Task<ApplicationResultDto<Guid>> UpdateImageAsync(ProductImageUpdateDto dto, CancellationToken ct);
    
    Task<ApplicationResultDto<Guid>> DeleteAsync(IdDto dto, CancellationToken ct);
}