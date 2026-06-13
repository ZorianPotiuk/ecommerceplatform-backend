namespace ECommercePlatform.Infrastructure.Services.Payments.Security.CallbackHmac;

public sealed class PaymentCallbackSignatureMetadata
{
    public string Method { get; init; } = null!;
    public string Path { get; init; } = null!;
    public string? Timestamp { get; init; }
    public string? ProvidedSignature { get; init; }
}