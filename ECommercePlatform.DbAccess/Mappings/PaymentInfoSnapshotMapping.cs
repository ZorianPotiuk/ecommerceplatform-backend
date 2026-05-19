using ECommercePlatform.Core.Exceptions;
using ECommercePlatform.Core.ValueObjects;
using ECommercePlatform.DbAccess.Entities.Auxiliary;

namespace ECommercePlatform.DbAccess.Mappings;

public static class PaymentInfoSnapshotMappings
{
    public static PaymentInfoSnapshotEntity ToEntity(this PaymentInfoSnapshot paymentInfoSnapshot)
    {
        return paymentInfoSnapshot is null
            ? throw new ArgumentNullException(nameof(paymentInfoSnapshot))
            : new PaymentInfoSnapshotEntity
        {
            PaymentProvider = paymentInfoSnapshot.PaymentProvider,
            TransactionId = paymentInfoSnapshot.TransactionId,
            PaidAtUtc = paymentInfoSnapshot.PaidAtUtc,
            Currency = paymentInfoSnapshot.Currency
        };
    }

    public static PaymentInfoSnapshot ToDomain(this PaymentInfoSnapshotEntity entity)
    {
        var result = PaymentInfoSnapshot.Create(
            entity.PaymentProvider, entity.TransactionId, entity.PaidAtUtc, entity.Currency);

        if (result.IsFailure)
            throw new InvalidStoredValueException(nameof(PaymentInfoSnapshot), result.Error);

        return result.Value;
    }
}