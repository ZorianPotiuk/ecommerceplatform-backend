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

        if (quantity <= 0)
            errors.Add(new Error(Code: "item_snapshot.quantity.invalid_value", Message: "Quantity must be greater than zero"));
        
        if (product is null)
            errors.Add(new Error(Code: "item_snapshot.product.empty", Message: "Product can't be null"));
 
        if(errors.Any)
            return Result.Failure<ItemSnapshot, IReadOnlyList<Error>>(errors.Items);

        var itemSnapshot = new ItemSnapshot(orderId, product.Id, product.Name, product.Price, quantity);

        return Result.Success<ItemSnapshot, IReadOnlyList<Error>>(itemSnapshot);
    }

    internal static Result<ItemSnapshot, IReadOnlyList<Error>> Rehydrate(Guid orderId, Guid productId, string productName, decimal unitPrice, int quantity)
    {
        var errors = new ErrorList();

        if (orderId == Guid.Empty)
            errors.Add(new Error(Code: "item_snapshot.order_id.empty", Message: "Order Id is required", Field: nameof(orderId)));

        if (productId == Guid.Empty)
            errors.Add(new Error(Code: "item_snapshot.product_id.empty", Message: "Product Id is required", Field: nameof(productId)));

        if (string.IsNullOrWhiteSpace(productName))
            errors.Add(new Error(Code: "item_snapshot.product_name.empty", Message: "Product name is required", Field: nameof(productName)));

        if (unitPrice <= 0)
            errors.Add(new Error(Code: "item_snapshot.unit_price.invalid_value", Message: "Unit price must be greater than zero", Field: nameof(unitPrice)));

        if (quantity <= 0)
            errors.Add(new Error(Code: "item_snapshot.quantity.invalid_value", Message: "Quantity must be greater than zero", Field: nameof(quantity)));

        if (errors.Any)
            return Result.Failure<ItemSnapshot, IReadOnlyList<Error>>(errors.Items);

        var itemSnapshot = new ItemSnapshot(orderId, productId, productName, unitPrice, quantity);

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
