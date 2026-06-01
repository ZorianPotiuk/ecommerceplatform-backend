using System.Text.Json.Serialization;

namespace ECommercePlatform.Core.PersistenceModels.PendingOrders;

public sealed class PendingOrderItemJson
{
    [JsonPropertyName("productId")]
    public Guid ProductId { get; init; }

    [JsonPropertyName("productName")]
    public string ProductName { get; init; } = null!;

    [JsonPropertyName("unitPrice")]
    public decimal UnitPrice { get; init; }

    [JsonPropertyName("quantity")]
    public int Quantity { get; init; }
    
}