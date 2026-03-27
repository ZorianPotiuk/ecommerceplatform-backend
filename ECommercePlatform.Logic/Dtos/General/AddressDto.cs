namespace ECommercePlatform.Logic.Dtos;

public record AddressDto(string Country, string City, string Street, string PostalCode, string? Region, string? Apartment, string? AdditionalInfo);