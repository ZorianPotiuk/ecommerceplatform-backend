using ECommercePlatform.Core.Models;
using ECommercePlatform.DbAccess.Entities.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommercePlatform.DbAccess.Extensions;
using ECommercePlatform.Core.Enums;

namespace ECommercePlatform.DbAccess.Configurations;

internal class ProductEntityConfiguration : IEntityTypeConfiguration<ProductEntity>
{
    public void Configure(EntityTypeBuilder<ProductEntity> builder)
    {
        const string HeightColumnName = "ProductHeight";
        const string LengthColumnName = "ProductLength";
        const string WidthColumnName = "ProductWidth";
        const string WeightColumnName = "WeightGrams";
        const string StocksColumnName = "Stocks";
        const string PriceColumnName = "Price";
        const string ProductCategoryColumnName = "ProductCategory";
        const int minSize = 1;
        const int minWeight = 1;
        const decimal minPrice = 0.01m;
       
        builder.ToTable(ProductEntity.TableName , tb => 
        {
            tb.HasAllowedEnumValues<ProductEntity, Category>(ProductCategoryColumnName);
            tb.HasMinValue(PriceColumnName, minPrice);
            tb.HasMinValue(StocksColumnName, 0);
            tb.HasIntRange(WeightColumnName, minWeight, (int)Product.MaxWeightGramsValue);
            tb.HasIntRange(HeightColumnName, minSize, (int)Product.MaxDimensionsMillimetersValues.Height);
            tb.HasIntRange(LengthColumnName, minSize, (int)Product.MaxDimensionsMillimetersValues.Length);
            tb.HasIntRange(WidthColumnName, minSize, (int)Product.MaxDimensionsMillimetersValues.Width);
        } 
        ).HasKey(p => p.Id);

        builder.HasMany(p => p.Reservations)
               .WithOne(r => r.Product)
               .HasForeignKey(r => r.ProductId)
               .OnDelete(DeleteBehavior.Restrict);
        
        builder.Property(p => p.Name)
               .IsRequired()
               .HasMaxLength(Product.MaxProductNameLength);

        builder.Property(p => p.Description)
               .IsRequired()
               .HasMaxLength(Product.MaxDescriptionLength);

        builder.Property(p => p.Stocks)
               .HasColumnName(StocksColumnName)
               .IsRequired();

        builder.Property(p => p.ProductCategory)
               .HasConversion<int>()
               .HasColumnName(ProductCategoryColumnName)
               .IsRequired();

        builder.Property(p => p.Price)
               .HasColumnName(PriceColumnName)
               .HasPrecision(18, 2)
               .IsRequired();

        builder.Property(p => p.WeightGrams)
               .HasColumnName(WeightColumnName)
               .IsRequired();

        builder.ComplexProperty(p => p.DimensionsMillimetersEntity, dimensionsBuilder =>
        {
            dimensionsBuilder.Property(d => d.Height)
                          .HasColumnName(HeightColumnName)
                          .IsRequired();
            dimensionsBuilder.Property(d => d.Length)
                          .HasColumnName(LengthColumnName)
                          .IsRequired();
            dimensionsBuilder.Property(d => d.Width)
                          .HasColumnName(WidthColumnName)
                          .IsRequired();
        }
        );
    }
}
