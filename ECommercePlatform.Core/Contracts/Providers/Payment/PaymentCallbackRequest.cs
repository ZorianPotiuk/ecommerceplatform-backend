
namespace ECommercePlatform.Core.Contracts.Providers.Payment;

public record PaymentCallbackRequest(
    string PaymentToken, 
    string TransactionId, 
    DateTime PaidAtUtc, 
    string PaymentProvider, 
    string Currency);