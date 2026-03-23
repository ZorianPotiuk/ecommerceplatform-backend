using ECommercePlatform.Core.Filters;
using ECommercePlatform.DbAccess.Entities.Main;

namespace ECommercePlatform.DbAccess.Extensions;

public static class UserQueryExtensions
{
    public static IQueryable<UserEntity> ApplyFilters(
        this IQueryable<UserEntity> query,
        UserFilters filters)
    {
        if (filters.Name is not null)
        {
            query = query.Where(u => u.Name == filters.Name);
        }

        if (filters.Surname is not null)
        {
            query = query.Where(u => u.Surname == filters.Surname);
        }

        if (filters.UserRole.HasValue)
        {
            query = query.Where(u => u.UserRole == filters.UserRole.Value);
        }

        if (filters.PhoneNumber is not null)
        {
            query = query.Where(u => u.PhoneNumber == filters.PhoneNumber);
        }

        if (filters.Country is not null)
        {
            query = query.Where(u =>
                u.DeliveryAddressEntity.Country == filters.Country);
        }

        if (filters.City is not null)
        {
            query = query.Where(u =>
                u.DeliveryAddressEntity.City == filters.City);
        }

        if (filters.Street is not null)
        {
            query = query.Where(u =>
                u.DeliveryAddressEntity.Street == filters.Street);
        }

        if (filters.PostalCode is not null)
        {
            query = query.Where(u =>
                u.DeliveryAddressEntity.PostalCode == filters.PostalCode);
        }

        if (filters.Region is not null)
        {
            query = query.Where(u =>
                u.DeliveryAddressEntity.Region == filters.Region);
        }

        if (filters.Apartment is not null)
        {
            query = query.Where(u =>
                u.DeliveryAddressEntity.Apartment == filters.Apartment);
        }

        return query;
    }
}