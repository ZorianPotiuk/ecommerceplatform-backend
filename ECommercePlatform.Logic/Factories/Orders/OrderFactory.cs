using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.PersistenceModels.PendingOrders;
using ECommercePlatform.Core.Results;
using ECommercePlatform.Core.ValueObjects;

namespace ECommercePlatform.Logic.Factories.Orders;

public static class OrderFactory
{
    public static Result<Order, IReadOnlyList<Error>> Create(
        PendingOrderJson pendingOrder, ItemSnapshot[] snapshots, DeliveryInfoSnapshot deliverySnapshot,
        PaymentInfoSnapshot paymentSnapshot)
    {
        return Order.Create(
            id: pendingOrder.OrderId,
            userId: pendingOrder.UserId,
            itemsSnapshots: snapshots,
            finalPrice: pendingOrder.FinalPrice,
            creationTime: DateTime.UtcNow,
            status: OrderStatus.DeliveryConfirmationPending,
            deliverySnapshot: deliverySnapshot,
            paymentSnapshot: paymentSnapshot);
    }
}