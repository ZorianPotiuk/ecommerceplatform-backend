using ECommercePlatform.Core.Filters;
using ECommercePlatform.Logic.Dtos;

namespace ECommercePlatform.Logic.Mappers;

public class ProductFiltersMapping
{
    public static ProductFilters ToFilters(ProductFiltersDto dto)
        => new ProductFilters
        {
            MinPrice = dto.MinPrice,
            MaxPrice = dto.MaxPrice
        };
}