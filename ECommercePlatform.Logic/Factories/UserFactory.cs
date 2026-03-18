using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.Results;
using ECommercePlatform.Core.ValueObjects;
using ECommercePlatform.Logic.Dtos;

namespace ECommercePlatform.Logic.Factories;

public static class UserFactory
{
    public static Result<User, IReadOnlyList<Error>> Create(UserDto userDto)
    {
        var errors = new ErrorList();

        Address? address = null;

        if (userDto.AddressDto is not null)
        {
            var addressResult = AddressFactory.Create(userDto.AddressDto);

            if (addressResult.IsFailure)
            {
                errors.AddRange(addressResult.Error);
            }
            else
            {
                address = addressResult.Value;
            }
        }

        var phoneNumberResult = PhoneNumber.Create(userDto.PhoneNumber);

        if (phoneNumberResult.IsFailure)
            errors.Add(phoneNumberResult.Error);

        if (errors.Any) 
            return Result.Failure<User,IReadOnlyList<Error>>(errors.Items);

        return User.Create(
            id: Guid.NewGuid(),
            name: userDto.Name,
            surname: userDto.Surname,
            email: userDto.Email,
            passwordHash: userDto.Password,
            userRole: (Role)userDto.role,
            phoneNumber: phoneNumberResult.Value,
            deliveryAddress: address);
    }
}
