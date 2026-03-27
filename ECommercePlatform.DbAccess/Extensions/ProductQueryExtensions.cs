using System.Linq.Expressions;
using ECommercePlatform.Core.Filters;
using ECommercePlatform.DbAccess.Entities.Main;

namespace ECommercePlatform.DbAccess.Extensions;

public static class ProductQueryExtensions
{
    public static IQueryable<ProductEntity> ApplyProductFilters(
        this IQueryable<ProductEntity> query,
        ProductFilters filters)
    {
        if (filters.MinPrice is not null)
        {
            query = query.Where(p => p.Price >= filters.MinPrice);
        }
        
        if (filters.MaxPrice is not null)
        {
            query = query.Where(p => p.Price <= filters.MaxPrice);
        }
        
        return query;
    }
}