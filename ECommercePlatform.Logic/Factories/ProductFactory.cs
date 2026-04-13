using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.Primitives;
using ECommercePlatform.Core.Results;
using ECommercePlatform.Logic.Dtos;

namespace ECommercePlatform.Logic.Factories;

public static class ProductFactory
{
    public static Result<Product, IReadOnlyList<Error>> Create(ProductCreateDto productDto, Category category)
    {
        var dimensions = new Dimensions(
            height: (uint)productDto.Height,
            width: (uint)productDto.Width,
            length: (uint)productDto.Length);

        var product = Product.Create(
            id: Guid.NewGuid(),
            name: productDto.Name,
            description: productDto.Description,
            stocks: productDto.Stocks,
            productCategory: category,
            price: productDto.Price,
            weightGrams: (uint)productDto.Weight,
            dimensions: dimensions,
            imageUrl: null
        );

        return product;
    }
    
    public static Result<Product, IReadOnlyList<Error>> BuildUpdated(Product productToUpdate, ProductUpdateDto productUpdateDto)
    {
        var errors = new ErrorList();

        if (productToUpdate is null)
        {
            errors.Add(new Error("ProductUpdate.Product.Null", "Product to update cannot be null."));
            return Result.Failure<Product, IReadOnlyList<Error>>(errors.Items);
        }

        if (productUpdateDto is null)
        {
            errors.Add(new Error("ProductUpdate.Dto.Null", "Product update dto cannot be null."));
            return Result.Failure<Product, IReadOnlyList<Error>>(errors.Items);
        }

        var dimensions = productToUpdate.DimensionsMillimeters;

        if (productUpdateDto.Dimensions is not null)
        {
            dimensions = new Dimensions(
                productUpdateDto.Dimensions.Length,
                productUpdateDto.Dimensions.Width,
                productUpdateDto.Dimensions.Height);
        }

        return Product.Create(
            id: productToUpdate.Id,
            name: productUpdateDto.Name ?? productToUpdate.Name,
            description: productUpdateDto.Description ?? productToUpdate.Description,
            stocks: productToUpdate.Stocks,
            productCategory: productToUpdate.ProductCategory,
            price: productUpdateDto.Price ?? productToUpdate.Price,
            weightGrams: productUpdateDto.WeightGrams ?? productToUpdate.WeightGrams,
            dimensions: dimensions,
            imageUrl: productToUpdate.ImageUrl);
    }
}