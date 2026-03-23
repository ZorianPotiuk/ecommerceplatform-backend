using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Filters;
using ECommercePlatform.Logic.Dtos;

namespace ECommercePlatform.Logic.Mappers;

public static class UsersFiltersMapping
{
    public static UserFilters ToFilters(UsersFiltersDto dto)
    {
        return new UserFilters
        {
            Name = dto.Name,
            Surname = dto.Surname,
            UserRole = (Role?)dto.UserRole,
            PhoneNumber = dto.PhoneNumber,
            Country = dto.Country,
            City = dto.City,
            Street = dto.Street,
            PostalCode = dto.PostalCode,
            Region = dto.Region,
            Apartment = dto.Apartment
        };
    }
}