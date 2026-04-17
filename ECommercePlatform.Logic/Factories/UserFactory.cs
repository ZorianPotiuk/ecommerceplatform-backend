using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.Results;
using ECommercePlatform.Core.ValueObjects;
using ECommercePlatform.Logic.Dtos;

namespace ECommercePlatform.Logic.Factories;

public static class UserFactory
{
    public static Result<User, IReadOnlyList<Error>> Create(UserCreateDto userCreateDto)
    {
        var errors = new ErrorList();

        Address? address = null;

        if (userCreateDto.AddressDto is not null)
        {
            var addressResult = AddressFactory.Create(userCreateDto.AddressDto);

            if (addressResult.IsFailure)
            {
                errors.AddRange(addressResult.Error);
            }
            else
            {
                address = addressResult.Value;
            }
        }

        var phoneNumberResult = PhoneNumber.Create(userCreateDto.PhoneNumber);

        if (phoneNumberResult.IsFailure)
            errors.Add(phoneNumberResult.Error);

        if (errors.Any) 
            return Result.Failure<User,IReadOnlyList<Error>>(errors.Items);

        return User.Create(
            id: Guid.NewGuid(),
            name: userCreateDto.Name,
            surname: userCreateDto.Surname,
            email: userCreateDto.Email,
            passwordHash: userCreateDto.Password,
            userRole: (Role)userCreateDto.Role,
            isActive: userCreateDto.IsActive,
            phoneNumber: phoneNumberResult.Value,
            deliveryAddress: address);
    }

    public static Result<User, IReadOnlyList<Error>> BuildUpdated( User userToUpdate, UserUpdateDto userUpdateDto)
    {
        var errors = new ErrorList();

        if (userToUpdate is null)
        {
            errors.Add(new Error("UserUpdate.User.Null", "User to update cannot be null."));
            return Result.Failure<User, IReadOnlyList<Error>>(errors.Items);
        }

        if (userUpdateDto is null)
        {
            errors.Add(new Error("UserUpdate.Dto.Null", "User update dto cannot be null."));
            return Result.Failure<User, IReadOnlyList<Error>>(errors.Items);
        }

        Address? address = ResolveDeliveryAddress(userToUpdate, userUpdateDto, errors);

        var phoneNumber = userToUpdate.UserPhoneNumber;
        
        if (userUpdateDto.PhoneNumber is not null)
        {
            var phResult = PhoneNumber.Create(userUpdateDto.PhoneNumber);
            
            if (phResult.IsSuccess)
            {
                phoneNumber = phResult.Value;
            }
            else
            {
                errors.Add(phResult.Error);   
            }
        }
        
        if (errors.Any)
        {
            return Result.Failure<User, IReadOnlyList<Error>>(errors.Items);
        }

        return User.Create(
            id: userToUpdate.Id,
            name: userUpdateDto.Name ?? userToUpdate.Name,
            surname: userUpdateDto.Surname ?? userToUpdate.Surname,
            email: userUpdateDto.Email ?? userToUpdate.Email,
            passwordHash: userToUpdate.PasswordHash,
            userRole: userToUpdate.UserRole,
            isActive: userToUpdate.IsActive,
            phoneNumber: phoneNumber,
            deliveryAddress: address);
    }
    
    private static Address? ResolveDeliveryAddress(User userToUpdate, UserUpdateDto userUpdateDto, ErrorList errors)
    {
        if (userUpdateDto.RemoveDeliveryAddress && userUpdateDto.DeliveryAddress is not null)
        {
            errors.Add(new Error(
                "UserUpdateDto.DeliveryAddress.Conflict",
                "DeliveryAddress and RemoveDeliveryAddress cannot be set at the same time."));

            return null;
        }

        if (userUpdateDto.RemoveDeliveryAddress)
            return null;

        if (userUpdateDto.DeliveryAddress is null)
            return userToUpdate.DeliveryAddress;
        
        var addressResult = AddressFactory.Create(userUpdateDto.DeliveryAddress);

        if (addressResult.IsFailure)
        {
            errors.AddRange(addressResult.Error);
            return null;
        }

        return addressResult.Value;
    }
}
