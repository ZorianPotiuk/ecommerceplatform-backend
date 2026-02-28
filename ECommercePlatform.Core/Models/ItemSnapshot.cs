using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Results;

namespace ECommercePlatform.Core.Models;

public class ItemSnapshot
{
    public Guid OrderId { get;}
    public Guid ProductId { get;}
    public string ProductName { get;}
    public decimal UnitPrice { get;}
    public int Quantity { get;}
    public decimal TotalPrice => UnitPrice * Quantity;

    public static Result<ItemSnapshot, IReadOnlyList<Error>> Create(Guid orderId, Product product, int quantity)
    {
        var errors = new ErrorList();

        if (orderId == Guid.Empty)
            errors.Add(new Error(Code: "item_snapshot.order_id.empty", Message: "Order Id is required", Field: nameof(orderId)));

        if (product is null)
            errors.Add(new Error(Code: "item_snapshot.product.empty", Message: "Product can't be null"));
 
        if (quantity <= 0)
            errors.Add(new Error(Code: "item_snapshot.quantity.invalid_value", Message: "Quantity must be greater than zero"));

        if(errors.Any)
            return Result.Failure<ItemSnapshot, IReadOnlyList<Error>>(errors.Items);

        var itemSnapshot = new ItemSnapshot(Guid.NewGuid(), product.Id, product.Name, product.Price, quantity);

        return Result.Success<ItemSnapshot, IReadOnlyList<Error>>(itemSnapshot);
    }

    private ItemSnapshot(Guid orderId ,Guid productId , string productName , decimal unitPrice , int quantity)
    {
        OrderId = orderId;
        ProductId = productId;
        ProductName = productName;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }
}
