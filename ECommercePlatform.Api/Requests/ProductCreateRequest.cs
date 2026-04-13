namespace ECommercePlatform.Api.Requests;

public record ProductCreateRequest
    (string Name,string Description,int Stocks, decimal Price,int Weight,
    int Length,int Width,int Height , IFormFile? Image);