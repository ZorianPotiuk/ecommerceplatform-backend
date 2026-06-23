using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Contracts.Providers.Payment;
using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Results;
using ECommercePlatform.Core.ValueObjects;

namespace ECommercePlatform.Logic.Factories.Orders;

public static class PaymentInfoSnapshotFactory
{
    public static Result<PaymentInfoSnapshot, IReadOnlyList<Error>> Create(PaymentCallbackRequest callbackRequest)
    {

        if (!Enum.TryParse<PaymentProvider>(callbackRequest.PaymentProvider, ignoreCase: true, out var provider))
            return Result.Failure<PaymentInfoSnapshot, IReadOnlyList<Error>>(
                [new Error(
                    Code: "payment_info_snapshot.payment_provider.invalid",
                    Message:"Can't cast payment provider to enum"
                    )]);
            
        return PaymentInfoSnapshot.Create(
            paymentProvider: provider,
            transactionId: callbackRequest.TransactionId,
            paidAtUtc: callbackRequest.PaidAtUtc,
            currency: callbackRequest.Currency);
    }
}