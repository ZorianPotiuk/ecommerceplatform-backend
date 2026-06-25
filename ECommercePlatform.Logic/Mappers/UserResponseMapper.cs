using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.ValueObjects;
using ECommercePlatform.Logic.Dtos.Response;

namespace ECommercePlatform.Logic.Mappers;

public static class UserResponseMapper
{
    public static UserResponseDto ToDto(this User user)
    {
        return new UserResponseDto
        {
            Id = user.Id,
            Name = user.Name,
            Surname = user.Surname,
            Email = user.Email,
            Role = user.UserRole.ToString(),
            IsActive = user.IsActive,
            PhoneNumber = user.UserPhoneNumber.Value,
            DeliveryAddress = user.DeliveryAddress?.ToDto()
        };
    }

    private static UserAddressResponseDto ToDto(this Address address)
    {
        return new UserAddressResponseDto
        {
            Country = address.Country,
            City = address.City,
            Street = address.Street,
            PostalCode = address.PostalCode.Value,
            Region = address.Region,
            Apartment = address.Apartment,
            AdditionalInfo = address.AdditionalInfo
        };
    }
}