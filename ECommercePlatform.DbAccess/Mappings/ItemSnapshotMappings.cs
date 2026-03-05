using ECommercePlatform.Core.Exceptions;
using ECommercePlatform.Core.Models;
using ECommercePlatform.DbAccess.Entities.Main;

namespace ECommercePlatform.DbAccess.Mappings;

public static class ItemSnapshotMappings
{
    public static ItemSnapshotEntity ToEntity(this ItemSnapshot model)
    {
        return model is null
            ? throw new ArgumentNullException(nameof(model))
            : new ItemSnapshotEntity
            {
                OrderId = model.OrderId,
                ProductId = model.ProductId,
                ProductName = model.ProductName,
                UnitPrice = model.UnitPrice,
                Quantity = model.Quantity
            };
    }

    public static ItemSnapshot ToDomain(this ItemSnapshotEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var result = ItemSnapshot.Rehydrate(
            entity.OrderId,
            entity.ProductId,
            entity.ProductName,
            entity.UnitPrice,
            entity.Quantity);

        if (result.IsFailure)
            throw new InvalidStoredDataException(nameof(ItemSnapshot), result.Error, entity.ProductId);

        return result.Value;
    }
}