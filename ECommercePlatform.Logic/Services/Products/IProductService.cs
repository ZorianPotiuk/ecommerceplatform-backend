using ECommercePlatform.Core.Models;
using ECommercePlatform.Logic.Dtos;

namespace ECommercePlatform.Logic.Services.Products;

public interface IProductService
{
    Task<ApplicationResultDto<List<Product>>> GetAll(CancellationToken ct);

    Task<ApplicationResultDto<Product>> GetById(Guid id, CancellationToken ct);

    Task<ApplicationResultDto<Guid>> Create(ProductDto productRequest, CancellationToken ct);
    
    Task<ApplicationResultDto<List<Product>>> GetAllByFilters(ProductFiltersDto request, CancellationToken ct);

    Task<ApplicationResultDto<List<Product>>> GetByName(NameDto request, CancellationToken ct);
}