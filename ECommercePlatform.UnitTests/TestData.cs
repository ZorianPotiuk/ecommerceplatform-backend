using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.Primitives;
using ECommercePlatform.Core.ValueObjects;
using ECommercePlatform.Core.PersistenceModels.PendingOrders;
namespace ECommercePlatform.UnitTests;
public static class TestData
{
    public static Product Product(int stocks = 10) => ECommercePlatform.Core.Models.Product.Create(
        Guid.NewGuid(), "Test-product", "Test description", stocks, Category.GeneralProduct,
        100m, 500, new Dimensions(100, 100, 30), null).Value;
    public static DeliveryInfoSnapshot Delivery() => DeliveryInfoSnapshot.Create(
        DeliveryMethod.ParcelLocker, "Marek", PhoneNumber.Create("+48123456789").Value,
        20m, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3)), null, PickupPointCode.Create("TEST001").Value).Value;
    public static Order Order(OrderStatus status = OrderStatus.DeliveryConfirmationPending)
    {
        var id = Guid.NewGuid();
        var items = new[] { ItemSnapshot.Create(id, Product(), 2).Value };
        return ECommercePlatform.Core.Models.Order.Create(id, Guid.NewGuid(), items, 220m,
            DateTime.UtcNow.AddSeconds(-1), status, Delivery(),
            PaymentInfoSnapshot.Create(PaymentProvider.FakeProvider, "tx_" + Guid.NewGuid().ToString("N"), DateTime.UtcNow, "PLN").Value).Value;
    }
    public static PendingOrderJson Pending(Order order) => new()
    {
        OrderId = order.Id, UserId = order.UserId, FinalPrice = order.FinalPrice,
        Payment = new() { PaymentToken = "pay_" + Guid.NewGuid().ToString("N"), PaymentUrl = "http://localhost/pay", PaymentProvider = PaymentProvider.FakeProvider, Currency = "PLN" },
        Items = order.ItemsSnapshots.Select(i => new PendingOrderItemJson { ProductId = i.ProductId, ProductName = i.ProductName, UnitPrice = i.UnitPrice, Quantity = i.Quantity }).ToArray(),
        Delivery = new() { DeliveryMethod = DeliveryMethod.ParcelLocker, RecipientName = "Marek", RecipientPhoneNumber = "+48123456789", DeliveryPrice = 20m, EstimatedDeliveryDateUtc = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3)), PickupPointCode = "TEST001" }
    };
}
