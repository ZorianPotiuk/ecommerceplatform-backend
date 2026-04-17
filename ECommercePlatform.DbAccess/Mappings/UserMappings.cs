using ECommercePlatform.Core.Exceptions;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.ValueObjects;
using ECommercePlatform.DbAccess.Entities.Main;

namespace ECommercePlatform.DbAccess.Mappings;

public static class UserMappings
{
    public static UserEntity ToEntity(this User model)
    {
        return model is null
            ? throw new ArgumentNullException(nameof(model))
            : new UserEntity
            {
                Id = model.Id,
                Name = model.Name,
                Surname = model.Surname,
                Email = model.Email,
                PasswordHash = model.PasswordHash,
                UserRole = model.UserRole,
                IsActive = model.IsActive,
                PhoneNumber = model.UserPhoneNumber.Value,
                DeliveryAddressEntity = model.DeliveryAddress?.ToEntity()
            };
    }

    public static User ToDomain(this UserEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var phoneNumberResult = PhoneNumber.Create(entity.PhoneNumber);

        if (phoneNumberResult.IsFailure)
            throw new InvalidStoredValueException(nameof(PhoneNumber), [phoneNumberResult.Error]);

        var address = entity.DeliveryAddressEntity?.ToDomain();

        var userResult = User.Create(
            entity.Id,
            entity.Name,
            entity.Surname,
            entity.Email,
            entity.PasswordHash,
            entity.UserRole,
            entity.IsActive,
            phoneNumberResult.Value,
            address
        );

        if (userResult.IsFailure)
            throw new InvalidStoredDataException(nameof(User), userResult.Error, entity.Id);

        return userResult.Value;
    }
}
