using System.Collections.Immutable;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.Exceptions;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Core.PersistenceModels.PendingOrders;

namespace ECommercePlatform.DbAccess.Redis.Services;

public class ItemsRehydrationService : IItemsRehydrationService
{
    public ItemSnapshot[] RehydrateFromJson(PendingOrderJson pendingOrderJson)
    {
        var itemsResult = pendingOrderJson.Items.Select(i
            => ItemSnapshot.Rehydrate(
                orderId: pendingOrderJson.OrderId,
                productId: i.ProductId,
                productName: i.ProductName,
                unitPrice: i.UnitPrice,
                quantity: i.Quantity
            )).ToList();
        
        var errors = itemsResult.Where(r => r.IsFailure).SelectMany(r => r.Error).ToList();

        if (errors.Any())
            throw new InvalidStoredDataException("Redis Rehydration" ,errors ,pendingOrderJson.OrderId);

        return itemsResult.Select(r => r.Value).ToArray();
    }
}