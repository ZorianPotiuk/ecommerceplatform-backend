using ECommercePlatform.Core.Enums;

namespace ECommercePlatform.Logic.Dtos;

public class UsersFiltersDto
{
    public string? Name { get; init; }
    public string? Surname { get; init; }
    public int? UserRole { get; init; }
    public string? PhoneNumber { get; init; }

    public string? Country { get; init; }
    public string? City { get; init; }
    public string? Street { get; init; }
    public string? PostalCode { get; init; }
    public string? Region { get; init; }
    public string? Apartment { get; init; }
}