using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.ValueObjects;

namespace ECommercePlatform.Logic.Dtos;

public sealed record UserOrderDetailsDto(
    Guid Id,
    IReadOnlyCollection<ItemSnapshot> ItemsSnapshots,
    decimal FinalPrice,
    DateTime CreationTime,
    OrderStatus Status,
    DeliveryInfoSnapshot DeliveryInfoSnapshot);