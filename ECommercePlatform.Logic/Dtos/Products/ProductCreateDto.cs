namespace ECommercePlatform.Logic.Dtos;

public record ProductCreateDto(
    string Name,
    string Description,
    int Stocks,
    decimal Price,
    int Weight,
    int Length,
    int Width,
    int Height,
    Stream? ImageStream,
    string? ImageFileName);