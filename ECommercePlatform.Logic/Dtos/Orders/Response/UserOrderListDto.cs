using ECommercePlatform.Core.Enums;

namespace ECommercePlatform.Logic.Dtos;

public sealed record UserOrderListDto(
    Guid Id,
    OrderStatus Status,
    DateTime CreationTime,
    DateOnly? EstimatedDeliveryDateUtc,
    decimal FinalPrice,
    string Currency);