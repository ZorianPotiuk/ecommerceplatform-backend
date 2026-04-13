namespace ECommercePlatform.Api.Requests;

public class ProductImageUpdateRequest
{
    public Guid ProductId { get; init; }
    public required IFormFile Image { get; init; }
}