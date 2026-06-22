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
    public PaymentInfoSnapshot PaymentSnapshot { get; }
    
    private ItemSnapshot[] _itemsSnapshots;

    public static Result<Order, IReadOnlyList<Error>> Create(
    Guid id, Guid userId, ItemSnapshot[] itemsSnapshots, decimal finalPrice, DateTime creationTime, 
    OrderStatus status, DeliveryInfoSnapshot deliverySnapshot , PaymentInfoSnapshot paymentSnapshot)
    {
        var errors = ValidateConsistency(
            id, userId, itemsSnapshots, finalPrice, creationTime, status, deliverySnapshot, paymentSnapshot ,checkPayment:true);
        
        if (errors.Any)
            return Result.Failure<Order, IReadOnlyList<Error>>(errors.Items);

        var snapshotsCopy = itemsSnapshots.ToArray();

        var order = new Order(id, userId, snapshotsCopy, finalPrice, creationTime, status, deliverySnapshot!, paymentSnapshot!);
        return Result.Success<Order, IReadOnlyList<Error>>(order);
    }

    private static ErrorList ValidateConsistency(
        Guid id, Guid userId, ItemSnapshot[] itemsSnapshots, decimal finalPrice, DateTime creationTime,
        OrderStatus status, DeliveryInfoSnapshot deliverySnapshot, PaymentInfoSnapshot? paymentSnapshot , 
        bool checkPayment)
    {
        var errors = new ErrorList();

        bool isValidItemsSnapshots = IsValidItemsSnapshots(itemsSnapshots, errors);
        
        var isValidDeliverySnapshot = deliverySnapshot is not null;

        ValidateCreationTime(creationTime,errors);

        if (id == Guid.Empty)
            errors.Add(new Error(Code: "order.id.empty", Message: "Id is required", Field: nameof(id)));

        if (userId == Guid.Empty)
            errors.Add(new Error(Code: "order.user_id.empty", Message: "UserId is required", Field: nameof(userId)));

        if (!isValidDeliverySnapshot)
            errors.Add(new Error(Code: "order.delivery_snapshot.empty", Message: "DeliverySnapshot is required", Field: nameof(deliverySnapshot)));
        
        if (isValidItemsSnapshots && isValidDeliverySnapshot)
            ValidateFinalPrice(itemsSnapshots, finalPrice,deliverySnapshot.DeliveryPrice ,errors);

        if (!Enum.IsDefined(status))
            errors.Add(new Error(Code: "order.status.non_existent_value", Message: "Non existent order status", Field: nameof(status)));
        
        if (checkPayment && paymentSnapshot is null)
            errors.Add(new Error(Code: "order.payment_snapshot.empty", Message: "PaymentSnapshot is required", Field: nameof(PaymentSnapshot)));

        return errors;
    }

    public static ErrorList ValidateConsistencyBeforePay(
        Guid id, Guid userId, ItemSnapshot[] itemsSnapshots, decimal finalPrice, DateTime creationTime,
        OrderStatus status, DeliveryInfoSnapshot deliverySnapshot)
    {
        return ValidateConsistency(id, userId, itemsSnapshots, finalPrice, creationTime, status, deliverySnapshot,
            paymentSnapshot :null, checkPayment: false);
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

    private static void ValidateFinalPrice(ItemSnapshot[] itemsSnapshots, decimal finalPrice, decimal deliveryPrice , ErrorList errors )
    {
        if (finalPrice <= 0)
        {
            errors.Add(new Error(Code: "order.final_price.non_positive", Message: "FinalPrice must be greater than 0", Field: nameof(finalPrice)));

            return;
        }

        var expectedPrice = itemsSnapshots.Sum(x => x.TotalPrice) + deliveryPrice ;

        if (finalPrice != expectedPrice)
        {
            errors.Add(new Error(Code: "order.final_price.invalid_value", Message: "FinalPrice must equal the sum of item totals", Field: nameof(finalPrice)));
        }
    }

    private static void ValidateCreationTime(DateTime creationTime, ErrorList errors)
    {
        if (creationTime == default)
        {
            errors.Add(new Error(Code: "order.creation_time.empty", Message: "CreationTime is required", Field: nameof(creationTime)));
            return;
        }

        var nowUtc = DateTime.UtcNow;

        if (creationTime > nowUtc)
        {
            errors.Add(new Error(Code: "order.creation_time.in_future", Message: "CreationTime can't be in the future", Field: nameof(creationTime)));
        }
    }

    private Order(Guid id, Guid userId, ItemSnapshot[] itemsSnapshots, decimal finalPrice, DateTime creationTime, 
        OrderStatus status, DeliveryInfoSnapshot deliverySnapshot ,PaymentInfoSnapshot paymentSnapshot)
    {
        Id = id;
        UserId = userId;
        _itemsSnapshots = itemsSnapshots;
        FinalPrice = finalPrice;
        CreationTime = creationTime;
        Status = status;
        DeliveryInfoSnapshot = deliverySnapshot;
        PaymentSnapshot = paymentSnapshot;
    }
}
