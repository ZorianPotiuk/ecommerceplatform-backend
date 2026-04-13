using ECommercePlatform.Api.Requests;
using ECommercePlatform.Logic.Dtos;

namespace ECommercePlatform.Api.Mappings;

public static class ProductRequestMapper
{
    public static ProductCreateDto ToDto(ProductCreateRequest request)
    {
        return new ProductCreateDto
        (
            request.Name,
            request.Description,
            request.Stocks,
            request.Price,
            request.Weight,
            request.Length,
            request.Width,
            request.Height,
            request.Image?.OpenReadStream(),
            request.Image?.FileName
        );
    }

    public static ProductImageUpdateDto ToDto(ProductImageUpdateRequest request)
    {
        return new ProductImageUpdateDto
        {
            ProductId = request.ProductId,
            ImageStream = request.Image.OpenReadStream(),
            ImageFileName = request.Image.FileName
        };
    }
}