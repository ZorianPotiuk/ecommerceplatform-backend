namespace ECommercePlatform.Logic.Dtos.Response;

public sealed record UserResponseDto
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public string Surname { get; init; }
    public string Email { get; init; }
    public string Role { get; init; }
    public bool IsActive { get; init; }
    public string PhoneNumber { get; init; }
    public UserAddressResponseDto? DeliveryAddress { get; init; }
}

public sealed record UserAddressResponseDto
{
    public string Country { get; init; }
    public string City { get; init; }
    public string Street { get; init; }
    public string PostalCode { get; init; }
    public string? Region { get; init; }
    public string? Apartment { get; init; }
    public string? AdditionalInfo { get; init; }
}