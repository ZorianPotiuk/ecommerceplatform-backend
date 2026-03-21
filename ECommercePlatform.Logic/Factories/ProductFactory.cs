using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.Primitives;
using ECommercePlatform.Core.Results;
using ECommercePlatform.Logic.Dtos;

namespace ECommercePlatform.Logic.Factories;

public static class ProductFactory
{
    public static Result<Product, IReadOnlyList<Error>> Create(ProductDto productDto, Category category)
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
            imageUrl: productDto.ImageUrl
        );

        return product;
    }
}