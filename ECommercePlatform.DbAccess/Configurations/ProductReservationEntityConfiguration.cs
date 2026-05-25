using ECommercePlatform.DbAccess.Entities.Main;
using ECommercePlatform.DbAccess.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommercePlatform.DbAccess.Configurations;

internal class ProductReservationEntityConfiguration : IEntityTypeConfiguration<ProductReservationEntity>
{
    public void Configure(EntityTypeBuilder<ProductReservationEntity> builder)
    {
        const string orderIdColumnName = "OrderId";
        const string productIdColumnName = "ProductId";
        const string quantityColumnName = "Quantity";
        const string expiresAtUtcColumnName = "ExpiresAtUtc";

        builder.ToTable(ProductReservationEntity.TableName, tb =>
        {
            tb.HasMinValue(quantityColumnName, 1);
        }).HasKey(r => r.Id);

        builder.Property(r => r.OrderId)
            .HasColumnName(orderIdColumnName)
            .IsRequired();

        builder.Property(r => r.ProductId)
            .HasColumnName(productIdColumnName)
            .IsRequired();

        builder.Property(r => r.Quantity)
            .HasColumnName(quantityColumnName)
            .IsRequired();

        builder.Property(r => r.ExpiresAtUtc)
            .HasColumnName(expiresAtUtcColumnName)
            .IsRequired();

        builder.HasOne(r => r.Product)
            .WithMany(p => p.Reservations)
            .HasForeignKey(r => r.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(r => r.OrderId);

        builder.HasIndex(r => r.ExpiresAtUtc);

        builder.HasIndex(r => new { r.ProductId, r.ExpiresAtUtc });
    }
}