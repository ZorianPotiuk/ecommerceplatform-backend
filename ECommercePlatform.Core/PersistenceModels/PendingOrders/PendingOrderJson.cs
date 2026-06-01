using System.Text.Json.Serialization;

namespace ECommercePlatform.Core.PersistenceModels.PendingOrders;

public sealed class PendingOrderJson
{
    [JsonPropertyName("orderId")]
    public Guid OrderId { get; init; }

    [JsonPropertyName("userId")]
    public Guid UserId { get; init; }

    [JsonPropertyName("payment")]
    public PendingOrderPaymentJson Payment { get; init; } = null!;

    [JsonPropertyName("items")]
    public PendingOrderItemJson[] Items { get; init; } = [];

    [JsonPropertyName("delivery")]
    public PendingOrderDeliveryJson Delivery { get; init; } = null!;

    [JsonPropertyName("finalPrice")]
    public decimal FinalPrice { get; init; }

}