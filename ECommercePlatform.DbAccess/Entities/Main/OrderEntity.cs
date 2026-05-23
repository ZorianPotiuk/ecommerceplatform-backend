using ECommercePlatform.Core.Enums;
using ECommercePlatform.DbAccess.Entities.Auxiliary;

namespace ECommercePlatform.DbAccess.Entities.Main;

public sealed class OrderEntity
{
    public const string TableName = "Orders";

    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public decimal FinalPrice { get; set; }
    public DateTime CreationTime { get; set; }
    public OrderStatus Status { get; set; }
    public ICollection<ItemSnapshotEntity> ItemSnapshotEntities { get; set; } = new List<ItemSnapshotEntity>();
    public DeliveryInfoSnapshotEntity DeliveryInfoSnapshotEntity { get; set; } = null!;
    public PaymentInfoSnapshotEntity PaymentInfoSnapshotEntity { get; set; } = null!;
    public string TransactionId { get; set; } = null!;
    
}
