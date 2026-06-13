namespace ECommercePlatform.Infrastructure.Services.Payments.Security.CallbackHmac;

public sealed class PaymentCallbackHmacOptions
{
    public const string SectionName = "PaymentCallbackHmac";

    public string Secret { get; set; } = null!;
    public int TimestampToleranceMinutes { get; set; } = 5;
}