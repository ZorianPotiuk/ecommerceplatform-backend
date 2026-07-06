using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.ValueObjects;

namespace ECommercePlatform.Logic.Dtos;

public sealed record EmployeeActiveOrderDto(
    Guid Id,
    IReadOnlyCollection<ItemSnapshot> ItemsSnapshots,
    DateTime CreationTime,
    decimal FinalPrice,
    string Currency,
    OrderStatus Status,
    DeliveryInfoSnapshot DeliveryInfoSnapshot);