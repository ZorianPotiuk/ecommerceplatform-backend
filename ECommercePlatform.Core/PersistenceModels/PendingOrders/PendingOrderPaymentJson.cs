using System.Text.Json.Serialization;
using ECommercePlatform.Core.Enums;

namespace ECommercePlatform.Core.PersistenceModels.PendingOrders;

public sealed class PendingOrderPaymentJson
{
    [JsonPropertyName("paymentProvider")]
    public PaymentProvider PaymentProvider { get; init; }

    [JsonPropertyName("paymentToken")]
    public string PaymentToken { get; init; } = null!;

    [JsonPropertyName("paymentUrl")]
    public string PaymentUrl { get; init; } = null!;

    [JsonPropertyName("currency")]
    public string Currency { get; init; } = null!;

}