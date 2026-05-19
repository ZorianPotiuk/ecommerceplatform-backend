using ECommercePlatform.Core.Enums;

namespace ECommercePlatform.DbAccess.Entities.Auxiliary;

public sealed class PaymentInfoSnapshotEntity
{
    public PaymentProvider PaymentProvider { get; set; }
    public string TransactionId { get; set; } = null!;
    public DateTime PaidAtUtc { get; set; }
    public string Currency { get; set; } = null!;
}