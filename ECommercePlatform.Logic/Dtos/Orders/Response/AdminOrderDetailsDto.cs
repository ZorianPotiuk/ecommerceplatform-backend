using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.ValueObjects;

namespace ECommercePlatform.Logic.Dtos;

public sealed record AdminOrderDetailsDto(
    Guid Id,
    Guid UserId,
    IReadOnlyCollection<ItemSnapshot> ItemsSnapshots,
    decimal FinalPrice,
    DateTime CreationTime,
    OrderStatus Status,
    DeliveryInfoSnapshot DeliveryInfoSnapshot,
    PaymentInfoSnapshot PaymentInfoSnapshot);