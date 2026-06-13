using ECommercePlatform.Core.Enums;

namespace ECommercePlatform.Core.Contracts.Providers.Payment;

public sealed record CreatePaymentSessionResponse(string PaymentToken ,string PaymentUrl , string? Info );