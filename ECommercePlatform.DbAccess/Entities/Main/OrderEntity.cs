using ECommercePlatform.Core.Enums;
using ECommercePlatform.DbAccess.Entities.Auxiliary;

namespace ECommercePlatform.DbAccess.Entities.Main;

public sealed class OrderEntity
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public decimal FinalPrice { get; set; }
    public DateTime CreationTime { get; set; }
    public OrderStatus Status { get; set; }
    public ICollection<ItemSnapshotEntity> ItemsSnapshots { get; set; } = new List<ItemSnapshotEntity>();
    public DeliverySnapshotEntity DeliverySnapshot { get; set; } = null!;
}
