using ECommercePlatform.Core.Enums;

namespace ECommercePlatform.Core.Filters;

public sealed class UserFilters
{
    public string? Name { get; set; } 
    public string? Surname { get; set; }
    public Role? UserRole { get; set; }
    public string? PhoneNumber { get; set; } 
    public string? Country { get; set; } 
    public string? City { get; set; } 
    public string? Street { get; set; } 
    public string? PostalCode { get; set; }
    public string? Region { get; set; }
    public string? Apartment { get; set; }
}