namespace ECommercePlatform.DbAccess.Entities.Auxiliary;

public sealed class AddressEntity
{
    public string Country { get; set; } = null!;
    public string City { get; set; } = null!;
    public string Building { get; set; } = null!;
    public string PostalCode { get; set; } = null!;
    public string? Region { get; set; }
    public string? Apartment { get; set; }
    public string? AdditionalInfo { get; set; }
}