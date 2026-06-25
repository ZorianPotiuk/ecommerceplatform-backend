namespace ECommercePlatform.Logic.Dtos;

public sealed record NameDto(
    string Name,
    int PageNumber = 1,
    int PageSize = 20);