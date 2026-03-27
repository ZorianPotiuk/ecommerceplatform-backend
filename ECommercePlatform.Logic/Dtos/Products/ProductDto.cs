using Microsoft.AspNetCore.Http;

namespace ECommercePlatform.Logic.Dtos;

public record ProductDto(string Name,string Description,int Stocks, decimal Price,int Weight,
    int Length,int Width,int Height , IFormFile? Image);