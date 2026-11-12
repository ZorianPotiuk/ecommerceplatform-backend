using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.Primitives;
using ECommercePlatform.Core.ValueObjects;
namespace ECommercePlatform.UnitTests;
public class DomainTests
{
    [Theory]
    [InlineData(-1, 100, 500, "product.stocks.negative")]
    [InlineData(10, 0, 500, "product.price.non_positive")]
    [InlineData(10, -1, 500, "product.price.non_positive")]
    [InlineData(10, 100, 0, "product.weight_grams.zero")]
    [InlineData(10, 100, 5001, "product.weight_grams.too_large")]
    public void Invalid_product_is_rejected(int stock, int price, int weight, string error)
    {
        var result = Product.Create(Guid.NewGuid(), "Test", "Description", stock, Category.GeneralProduct,
            price, (uint)weight, new Dimensions(100, 100, 30), null);
        Assert.True(result.IsFailure);
        Assert.Contains(result.Error, e => e.Code == error);
    }
    [Fact] public void Zero_stock_product_is_valid() => Assert.Equal(0, TestData.Product(0).Stocks);
    
    [Theory] [InlineData(0)] [InlineData(-1)]
    public void Nonpositive_quantity_is_rejected(int quantity) => Assert.True(ItemSnapshot.Create(Guid.NewGuid(), TestData.Product(), quantity).IsFailure);
    
    [Fact] public void Snapshot_keeps_product_price_and_quantity()
    {
        var p = TestData.Product(); var item = ItemSnapshot.Create(Guid.NewGuid(), p, 3).Value;
        Assert.Equal(p.Id, item.ProductId); Assert.Equal(100m, item.UnitPrice); Assert.Equal(300m, item.TotalPrice);
    }
    
    [Theory] [InlineData(0)] [InlineData(200)] [InlineData(221)]
    public void Final_price_must_include_items_and_delivery(int price)
    {
        var o = TestData.Order();
        var result = Order.Create(o.Id, o.UserId, o.ItemsSnapshots.ToArray(), price, o.CreationTime, o.Status, o.DeliveryInfoSnapshot, o.PaymentSnapshot);
        Assert.True(result.IsFailure); Assert.Contains(result.Error, e => e.Code.StartsWith("order.final_price."));
    }
    
    [Fact] public void Empty_order_is_rejected()
    {
        var o = TestData.Order();
        Assert.True(Order.Create(o.Id, o.UserId, [], o.FinalPrice, o.CreationTime, o.Status, o.DeliveryInfoSnapshot, o.PaymentSnapshot).IsFailure);
    }
    
    [Theory] [InlineData("")] [InlineData("12345678")] [InlineData("+12")] [InlineData("+48abc12345")]
   
    public void Invalid_phone_is_rejected(string value) => Assert.True(PhoneNumber.Create(value).IsFailure);
    
    [Fact] 
    public void Phone_is_normalized() => Assert.Equal("+48123456789", PhoneNumber.Create(" +48 (123) 456-789 ").Value.Value);
    
    [Fact] 
    public void Currency_is_normalized() => Assert.Equal("PLN", PaymentInfoSnapshot.Create(PaymentProvider.FakeProvider, "tx", DateTime.UtcNow, " pln ").Value.Currency);
    
    [Fact] 
    public void Payment_timestamp_must_be_utc() => Assert.True(PaymentInfoSnapshot.Create(PaymentProvider.FakeProvider, "tx", DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified), "PLN").IsFailure);
    
    [Fact] 
    public void Payment_requires_transaction_id() => Assert.True(PaymentInfoSnapshot.Create(PaymentProvider.FakeProvider, " ", DateTime.UtcNow, "PLN").IsFailure);
    
    [Fact] 
    public void Courier_requires_address() => Assert.True(DeliveryInfoSnapshot.Create(DeliveryMethod.Courier, "Marek", PhoneNumber.Create("+48123456789").Value, 20m, null, null, null).IsFailure);
    
    [Fact] 
    public void Locker_requires_pickup_code() => Assert.True(DeliveryInfoSnapshot.Create(DeliveryMethod.ParcelLocker, "Marek", PhoneNumber.Create("+48123456789").Value, 20m, null, null, null).IsFailure);
}
