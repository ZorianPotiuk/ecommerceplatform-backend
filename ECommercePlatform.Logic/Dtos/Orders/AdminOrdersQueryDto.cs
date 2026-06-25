using ECommercePlatform.Core.Enums;

namespace ECommercePlatform.Logic.Dtos;

public sealed record AdminOrdersQueryDto(
    OrderStatus? Status,
    DateTime? CreatedFromUtc,
    DateTime? CreatedToUtc,
    OrderSortDirection SortDirection = OrderSortDirection.Descending,
    int PageNumber = 1,
    int PageSize = 20);