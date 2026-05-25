using ECommercePlatform.Core.Enums;
using ECommercePlatform.DbAccess.Entities.Auxiliary;

namespace ECommercePlatform.DbAccess.Entities.Main;

public sealed class ProductEntity
{
    public const string TableName = "Products";
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int Stocks { get; set; }
    public Category ProductCategory { get; set; }
    public decimal Price { get; set; }
    public int WeightGrams { get; set; }
    public DimensionsEntity DimensionsMillimetersEntity { get; set; } = null!;
    public string? ImageUrl { get; set; }
    public ICollection<ProductReservationEntity> Reservations { get; set; } = [];
}
