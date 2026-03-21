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
            phoneNumber: phoneNumberResult.Value,
            deliveryAddress: address);
    }
}
