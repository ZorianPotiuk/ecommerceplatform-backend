using ECommercePlatform.Core.Exceptions;
using ECommercePlatform.Core.ValueObjects;
using ECommercePlatform.DbAccess.Entities.Auxiliary;

namespace ECommercePlatform.DbAccess.Mappings;

public static class AddressMappings
{
    public static AddressEntity ToEntity(this Address model)
    {
        return model is null
            ? throw new ArgumentNullException(nameof(model))
            : new AddressEntity
            {
                Country = model.Country,
                City = model.City,
                Building = model.Building,
                PostalCode = model.PostalCode.Value,
                Region = model.Region,
                Apartment = model.Apartment,
                AdditionalInfo = model.AdditionalInfo
            };
    }

    public static Address ToDomain(this AddressEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var postalCodeResult = PostalCode.Create(entity.PostalCode);
        if (postalCodeResult.IsFailure)
            throw new InvalidStoredValueException(nameof(PostalCode), [postalCodeResult.Error]);

        var addressResult = Address.Create(
            entity.Country,
            entity.City,
            entity.Building,
            postalCodeResult.Value,
            entity.Region,
            entity.Apartment,
            entity.AdditionalInfo
        );

        if (addressResult.IsFailure)
            throw new InvalidStoredValueException(nameof(Address), addressResult.Error);

        return addressResult.Value;
    }
}
