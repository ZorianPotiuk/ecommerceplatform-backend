namespace ECommercePlatform.DbAccess.Entities.Main;

public class ProductReservationEntity
{
    public const string TableName = "ProductReservations";
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }

    public Guid ProductId { get; set; }

    public int Quantity { get; set; }

    public DateTime ExpiresAtUtc { get; set; }

    public ProductEntity Product { get; set; } = null!;
}