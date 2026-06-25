namespace ECommercePlatform.Logic.Dtos;

public sealed record PagedResponseDto<T>(
    IReadOnlyCollection<T> Items,
    int TotalCount,
    int PageNumber,
    int PageSize);