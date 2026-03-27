using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Logic.Dtos;

namespace ECommercePlatform.Logic.Services.Products;

public interface IProductPreparationService
{
    Task<ApplicationResultDto<Product>> PrepareToAdd(ProductDto productRequest,
        Category productCategory, CancellationToken ct);
}