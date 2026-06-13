using ECommercePlatform.Core.Contracts.Providers.Payment;
using ECommercePlatform.Infrastructure.Services.Payments.Security.CallbackHmac;

namespace ECommercePlatform.Infrastructure.Abstractions.Payments;

public interface IPaymentCallbackHmacSecurityService
{
    string Generate(PaymentCallbackRequest request, PaymentCallbackSignatureMetadata metadata);

    bool IsValid(PaymentCallbackRequest request, PaymentCallbackSignatureMetadata metadata);
}