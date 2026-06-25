namespace ECommercePlatform.Logic.Dtos;

public sealed record ProductFiltersDto(
    decimal? MinPrice,
    decimal? MaxPrice,
    int PageNumber = 1,
    int PageSize = 20);