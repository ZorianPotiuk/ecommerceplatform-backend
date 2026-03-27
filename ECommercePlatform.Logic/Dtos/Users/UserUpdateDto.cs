namespace ECommercePlatform.Logic.Dtos;

public sealed record UserUpdateDto
{
    public Guid UserId { get; init; }
    public string? Name { get; init; }
    public string? Surname { get; init; }
    public string? Email { get; init; }
    public string? PhoneNumber { get; init; }

    public AddressDto? DeliveryAddress { get; init; }
    public bool RemoveDeliveryAddress { get; init; }
}