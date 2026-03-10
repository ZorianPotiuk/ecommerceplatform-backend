using ECommercePlatform.Core.Exceptions;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.Primitives;
using ECommercePlatform.DbAccess.Entities.Main;

namespace ECommercePlatform.DbAccess.Mappings;

public static class ProductMappings
{
    public static ProductEntity ToEntity(this Product model)
    {
        return model is null
            ? throw new ArgumentNullException(nameof(model))
            : new ProductEntity
            {
                Id = model.Id,
                Name = model.Name,
                Description = model.Description,
                Stocks = model.Stocks,
                ProductCategory = model.ProductCategory,
                Price = model.Price,
                WeightGrams = checked((int)model.WeightGrams),
                DimensionsMillimetersEntity = model.DimensionsMillimeters.ToEntity(),
                ImageUrl = model.ImageUrl
            };
    }

    public static Product ToDomain(this ProductEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        Dimensions dimensions = entity.DimensionsMillimetersEntity.ToDomain();

        uint weightGrams = (uint)entity.WeightGrams;

        var productResult = Product.Create(
            entity.Id,
            entity.Name,
            entity.Description,
            entity.Stocks,
            entity.ProductCategory,
            entity.Price,
            weightGrams,
            dimensions,
            entity.ImageUrl);

        if (productResult.IsFailure)
            throw new InvalidStoredDataException(nameof(Product), productResult.Error, entity.Id);

        return productResult.Value;
    }
}
