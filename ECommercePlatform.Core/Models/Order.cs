using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Results;
using ECommercePlatform.Core.ValueObjects;

namespace ECommercePlatform.Core.Models;

public class Order
{
    public Guid Id { get; }
    public Guid UserId { get; }
    public IReadOnlyCollection<ItemSnapshot> ItemsSnapshots => _itemsSnapshots;
    public decimal FinalPrice { get; }
    public DateTime CreationTime { get; }
    public OrderStatus Status { get; }
    public DeliveryInfoSnapshot DeliveryInfoSnapshot { get; }

    private ItemSnapshot[] _itemsSnapshots;

    public static Result<Order, IReadOnlyList<Error>> Create(
    Guid id, Guid userId, ItemSnapshot[] itemsSnapshots, decimal finalPrice,
    DateTime creatinTime, OrderStatus status, DeliveryInfoSnapshot deliverySnapshot)
    {
        var errors = new ErrorList();

        bool isValidItemsSnapshots = IsValidItemsSnapshots(itemsSnapshots, errors);

        ValidateCreationTime(creatinTime,errors);

        if (id == Guid.Empty)
            errors.Add(new Error(Code: "order.id.empty", Message: "Id is required", Field: nameof(id)));

        if (userId == Guid.Empty)
            errors.Add(new Error(Code: "order.user_id.empty", Message: "UserId is required", Field: nameof(userId)));

        if (isValidItemsSnapshots)
            ValidateFinalPrice(itemsSnapshots, finalPrice, errors);

        if (!Enum.IsDefined(status))
            errors.Add(new Error(Code: "order.status.non_existent_value", Message: "Non existent order status", Field: nameof(status)));

        if (deliverySnapshot is null)
            errors.Add(new Error(Code: "order.delivery_snapshot.empty", Message: "DeliverySnapshot is required", Field: nameof(deliverySnapshot)));

        if (errors.Any)
            return Result.Failure<Order, IReadOnlyList<Error>>(errors.Items);

        var snapshotsCopy = itemsSnapshots.ToArray();

        var order = new Order(id, userId, snapshotsCopy, finalPrice, creatinTime, status, deliverySnapshot);
        return Result.Success<Order, IReadOnlyList<Error>>(order);
    }

    private static bool IsValidItemsSnapshots(ItemSnapshot[]? itemsSnapshots, ErrorList errors)
    {
        if (itemsSnapshots is null || itemsSnapshots.Length == 0)
        {
            errors.Add(new Error(Code: "order.items_snapshots.empty", Message: "ItemsSnapshots can't be empty", Field: nameof(itemsSnapshots)));

            return false;
        }

        if (itemsSnapshots.Any(x => x is null))
        {
            errors.Add(new Error(Code: "order.items_snapshots.contains_null", Message: "ItemsSnapshots can't contain null items", Field: nameof(itemsSnapshots)));

            return false;
        }

        return true;
    }

    private static void ValidateFinalPrice(ItemSnapshot[] itemsSnapshots, decimal finalPrice, ErrorList errors)
    {
        if (finalPrice <= 0)
        {
            errors.Add(new Error(Code: "order.final_price.non_positive", Message: "FinalPrice must be greater than 0", Field: nameof(finalPrice)));

            return;
        }

        var expectedPrice = itemsSnapshots.Sum(x => x.TotalPrice);

        if (finalPrice != expectedPrice)
        {
            errors.Add(new Error(Code: "order.final_price.invalid_value", Message: "FinalPrice must equal the sum of item totals", Field: nameof(finalPrice)));
        }
    }

    private static void ValidateCreationTime(DateTime creatinTime, ErrorList errors)
    {
        if (creatinTime == default)
        {
            errors.Add(new Error(Code: "order.creation_time.empty", Message: "CreationTime is required", Field: nameof(creatinTime)));
            return;
        }

        var nowUtc = DateTime.UtcNow;

        if (creatinTime > nowUtc)
        {
            errors.Add(new Error(Code: "order.creation_time.in_future", Message: "CreationTime can't be in the future", Field: nameof(creatinTime)));
        }
    }

    private Order(Guid id, Guid userId, ItemSnapshot[] itemsSnapshots, decimal finalPrice,
        DateTime creatinTime, OrderStatus status, DeliveryInfoSnapshot deliverySnapshot)
    {
        Id = id;
        UserId = userId;
        _itemsSnapshots = itemsSnapshots;
        FinalPrice = finalPrice;
        CreationTime = creatinTime;
        Status = status;
        DeliveryInfoSnapshot = deliverySnapshot;
    }
}
