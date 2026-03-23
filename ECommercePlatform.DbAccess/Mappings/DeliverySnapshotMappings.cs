using ECommercePlatform.Core.Exceptions;
using ECommercePlatform.Core.ValueObjects;
using ECommercePlatform.DbAccess.Entities.Auxiliary;

namespace ECommercePlatform.DbAccess.Mappings;

public static class DeliverySnapshotMappings
{
    public static DeliveryInfoSnapshotEntity ToEntity(this DeliveryInfoSnapshot model)
    {
        return model is null
            ? throw new ArgumentNullException(nameof(model))
            : new DeliveryInfoSnapshotEntity
            {
                DeliveryMethod = model.DeliveryMethod,
                RecipientName = model.RecipientName,
                RecipientPhoneNumber = model.RecipientPhoneNumber.Value,
                DeliveryPrice = model.DeliveryPrice,
                EstimatedDeliveryDateUtc = model.EstimatedDeliveryDateUtc,
                AddressEntity = model.Address?.ToEntity(),
                PickupPointCode = model.PickupPointCode?.Value
            };
    }

    public static DeliveryInfoSnapshot ToDomain(this DeliveryInfoSnapshotEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var phoneResult = PhoneNumber.Create(entity.RecipientPhoneNumber);
        if (phoneResult.IsFailure)
            throw new InvalidStoredValueException(nameof(PhoneNumber), [phoneResult.Error]);

        PickupPointCode? pickupPointCode = null;
        if (entity.PickupPointCode is not null)
        {
            var pickupResult = PickupPointCode.Create(entity.PickupPointCode);
            if (pickupResult.IsFailure)
                throw new InvalidStoredValueException(nameof(PickupPointCode), [pickupResult.Error]);

            pickupPointCode = pickupResult.Value;
        }

        var address = entity.AddressEntity?.ToDomain();

        var snapshotResult = DeliveryInfoSnapshot.Create(
            entity.DeliveryMethod,
            entity.RecipientName,
            phoneResult.Value,
            entity.DeliveryPrice,
            entity.EstimatedDeliveryDateUtc,
            address,
            pickupPointCode);

        if (snapshotResult.IsFailure)
            throw new InvalidStoredValueException(nameof(DeliveryInfoSnapshot), snapshotResult.Error);

        return snapshotResult.Value;
    }
}
