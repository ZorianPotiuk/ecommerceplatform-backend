namespace ECommercePlatform.Core.Contracts.Providers.Payment;

public sealed record CreatePaymentSessionRequest (string Amount, string Currency , TimeOnly Expire);