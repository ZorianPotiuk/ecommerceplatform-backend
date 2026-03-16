using ECommercePlatform.DbAccess.Entities.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommercePlatform.DbAccess.Extensions;
using ECommercePlatform.Core.Models;

namespace ECommercePlatform.DbAccess.Configurations;

internal class ItemSnapshotEntityConfiguration : IEntityTypeConfiguration<ItemSnapshotEntity>
{
    public void Configure(EntityTypeBuilder<ItemSnapshotEntity> builder)
    {
        const string UnitPriceColumnName = "UnitPrice";
        const string QuantityColumnName = "Quantity";
        const decimal minPrice = 0.01m;
        const int minQuantity = 1;

        builder.ToTable(ItemSnapshotEntity.TableName , t =>
        {
            t.HasMinValue(UnitPriceColumnName,minPrice);
            t.HasMinValue(QuantityColumnName,minQuantity);
        });

        builder.HasKey(ck => new { ck.OrderId , ck.ProductId });

        builder.Property(it => it.ProductName)
            .HasMaxLength(Product.MaxProductNameLength)
            .IsRequired();

        builder.Property(it => it.UnitPrice)
            .HasColumnName(UnitPriceColumnName)
            .HasPrecision(18, 2)
            .IsRequired();
        
        builder.Property(it => it.Quantity)
            .HasColumnName(QuantityColumnName)
            .IsRequired();

        builder.HasOne(it => it.OrderEntity)
            .WithMany(o => o.ItemSnapshotEntities)
            .HasForeignKey(it => it.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<ProductEntity>()
            .WithMany()
            .HasPrincipalKey(p => p.Id)
            .HasForeignKey(it => it.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
