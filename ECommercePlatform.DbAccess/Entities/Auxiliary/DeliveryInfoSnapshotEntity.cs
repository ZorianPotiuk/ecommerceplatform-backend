using ECommercePlatform.Core.Enums;

namespace ECommercePlatform.DbAccess.Entities.Auxiliary;

public sealed class DeliveryInfoSnapshotEntity
{
    public DeliveryMethod DeliveryMethod { get; set; }
    public string RecipientName { get; set; } = null!;
    public string RecipientPhoneNumber { get; set; } = null!;
    public decimal DeliveryPrice { get; set; }
    public DateOnly? EstimatedDeliveryDateUtc { get; set; }
    public AddressEntity? AddressEntity { get; set; }
    public string? PickupPointCode { get; set; }
}
