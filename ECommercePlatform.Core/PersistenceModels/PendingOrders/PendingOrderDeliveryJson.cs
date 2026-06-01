using System.Text.Json.Serialization;
using ECommercePlatform.Core.Enums;

namespace ECommercePlatform.Core.PersistenceModels.PendingOrders;

public sealed class PendingOrderDeliveryJson
{
    [JsonPropertyName("deliveryMethod")]
    public DeliveryMethod DeliveryMethod { get; init; }

    [JsonPropertyName("recipientName")]
    public string RecipientName { get; init; } = null!;

    [JsonPropertyName("recipientPhoneNumber")]
    public string RecipientPhoneNumber { get; init; } = null!;

    [JsonPropertyName("deliveryPrice")]
    public decimal DeliveryPrice { get; init; }

    [JsonPropertyName("estimatedDeliveryDateUtc")]
    public DateOnly? EstimatedDeliveryDateUtc { get; init; }

    [JsonPropertyName("address")]
    public PendingOrderAddressJson? Address { get; init; }

    [JsonPropertyName("pickupPointCode")]
    public string? PickupPointCode { get; init; }
}