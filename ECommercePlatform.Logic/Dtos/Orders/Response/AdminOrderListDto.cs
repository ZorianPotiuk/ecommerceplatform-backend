using ECommercePlatform.Core.Enums;

namespace ECommercePlatform.Logic.Dtos;

public sealed record AdminOrderListDto(
    Guid Id,
    Guid UserId,
    OrderStatus Status,
    DateTime CreationTime,
    DateOnly? EstimatedDeliveryDateUtc,
    decimal FinalPrice,
    string Currency);