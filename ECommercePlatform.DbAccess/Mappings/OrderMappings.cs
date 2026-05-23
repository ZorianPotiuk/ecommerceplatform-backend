using ECommercePlatform.Core.Exceptions;
using ECommercePlatform.Core.Models;
using ECommercePlatform.DbAccess.Entities.Main;

namespace ECommercePlatform.DbAccess.Mappings;

public static class OrderMappings
{
    public static OrderEntity ToEntity(this Order model)
    {
        return model is null
            ? throw new ArgumentNullException(nameof(model))
            : new OrderEntity
            {
                Id = model.Id,
                UserId = model.UserId,
                FinalPrice = model.FinalPrice,
                CreationTime = model.CreationTime,
                Status = model.Status,
                DeliveryInfoSnapshotEntity = model.DeliveryInfoSnapshot.ToEntity(),
                ItemSnapshotEntities = model.ItemsSnapshots
                    .Select(x => x.ToEntity())
                    .ToList(),
                PaymentInfoSnapshotEntity = model.PaymentSnapshot.ToEntity(),
                TransactionId = model.PaymentSnapshot.TransactionId
            };
    }

    public static Order ToDomain(this OrderEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var deliverySnapshot = entity.DeliveryInfoSnapshotEntity.ToDomain();

        var paymentInfoSnapshot = entity.PaymentInfoSnapshotEntity.ToDomain(entity.TransactionId);

        var items = entity.ItemSnapshotEntities
            .Select(x => x.ToDomain())
            .ToArray();

        var orderResult = Order.Create(
            entity.Id,
            entity.UserId,
            items,
            entity.FinalPrice,
            entity.CreationTime,
            entity.Status,
            deliverySnapshot,
            paymentInfoSnapshot);

        if (orderResult.IsFailure)
            throw new InvalidStoredDataException(nameof(Order), orderResult.Error, entity.Id);

        return orderResult.Value;
    }
}
