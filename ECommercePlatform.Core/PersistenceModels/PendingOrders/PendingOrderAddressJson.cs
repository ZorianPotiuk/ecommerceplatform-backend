using System.Text.Json.Serialization;

namespace ECommercePlatform.Core.PersistenceModels.PendingOrders;

public sealed class PendingOrderAddressJson
{
    [JsonPropertyName("country")]
    public string Country { get; init; } = null!;

    [JsonPropertyName("city")]
    public string City { get; init; } = null!;
    
    [JsonPropertyName("street")]
    public string Street { get; init; } = null!;

    [JsonPropertyName("postalCode")]
    public string PostalCode { get; init; } = null!;

    [JsonPropertyName("region")]
    public string? Region { get; init; }

    [JsonPropertyName("apartment")]
    public string? Apartment { get; init; }

    [JsonPropertyName("additionalInfo")]
    public string? AdditionalInfo { get; init; }
}