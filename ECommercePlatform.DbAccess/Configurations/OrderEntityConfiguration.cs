using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.ValueObjects;
using ECommercePlatform.DbAccess.Entities.Main;
using ECommercePlatform.DbAccess.Extensions;
using ECommercePlatform.DbAccess.Mappings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommercePlatform.DbAccess.Configurations;

internal class OrderEntityConfiguration : IEntityTypeConfiguration<OrderEntity>
{
    public void Configure(EntityTypeBuilder<OrderEntity> builder)
    {
        const string finalPriceColumnName = "FinalPrice";
        const string statusColumnName = "Status";

        const string deliveryMethodColumnName = "DeliveryMethod";
        const string recipientNameColumnName = "RecipientName";
        const string recipientPhoneNumberColumnName = "RecipientPhoneNumber";
        const string deliveryPriceColumnName = "DeliveryPrice";
        const string estimatedDeliveryDateUtcColumnName = "EstimatedDeliveryDateUtc";
        const string pickupPointCodeColumnName = "PickupPointCode";

        const string countryColumnName = "Country";
        const string cityColumnName = "City";
        const string streetColumnName = "Street";
        const string postalCodeColumnName = "PostalCode";
        const string regionColumnName = "Region";
        const string apartmentColumnName = "Apartment";
        const string additionalInfoColumnName = "AdditionalInfo";

        const string paymentProviderColumnName = "PaymentProvider";
        const string transactionIdColumnName = "TransactionId";
        const string paidAtUtcColumnName = "PaidAtUtc";
        const string currencyColumnName = "Currency";
        
        const decimal minPrice = 0.01m;

        builder.ToTable(OrderEntity.TableName, t =>
        {
            t.HasAllowedEnumValues<OrderEntity, OrderStatus>(statusColumnName);
            t.HasMinValue(finalPriceColumnName, minPrice);
            t.HasAllowedEnumValues<OrderEntity, PaymentProvider>(paymentProviderColumnName);
            t.HasAllowedEnumValues<OrderEntity, DeliveryMethod>(deliveryMethodColumnName);
            t.HasMinValue(deliveryPriceColumnName, minPrice);

            t.HasCheckConstraint(
                "CK_Orders_DeliveryInfo_Consistency",
                $@"
                (
                    ""{deliveryMethodColumnName}"" = {(int)DeliveryMethod.Courier}
                    AND ""{pickupPointCodeColumnName}"" IS NULL
                    AND ""{countryColumnName}"" IS NOT NULL
                    AND ""{cityColumnName}"" IS NOT NULL
                    AND ""{streetColumnName}"" IS NOT NULL
                    AND ""{postalCodeColumnName}"" IS NOT NULL
                    AND char_length(""{postalCodeColumnName}"") = {PostalCode.StandardPostalCodeLength}
                )
                OR
                (
                    (
                     ""{deliveryMethodColumnName}"" = {(int)DeliveryMethod.ParcelLocker} 
                     OR ""{deliveryMethodColumnName}"" = {(int)DeliveryMethod.PostOfficePickup}
                    )
                    AND ""{pickupPointCodeColumnName}"" IS NOT NULL
                    AND ""{countryColumnName}"" IS NULL
                    AND ""{cityColumnName}"" IS NULL
                    AND ""{streetColumnName}"" IS NULL
                    AND ""{postalCodeColumnName}"" IS NULL
                    AND ""{regionColumnName}"" IS NULL
                    AND ""{apartmentColumnName}"" IS NULL
                    AND ""{additionalInfoColumnName}"" IS NULL
                )");
        });

        builder.HasKey(o => o.Id);

        builder.Property(o => o.FinalPrice)
            .HasColumnName(finalPriceColumnName)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(o => o.CreationTime)
            .IsRequired();

        builder.Property(o => o.Status)
            .HasColumnName(statusColumnName)
            .HasConversion<int>()
            .IsRequired();

        builder.HasMany(o => o.ItemSnapshotEntities)
            .WithOne(it => it.OrderEntity);

        builder.HasOne<UserEntity>()
            .WithMany()
            .HasPrincipalKey(u => u.Id)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(o => o.TransactionId)
            .HasColumnName(transactionIdColumnName)
            .HasMaxLength(PaymentInfoSnapshot.MaxTransactionIdLength)
            .IsRequired();
        
        builder.HasIndex(x => x.TransactionId)
            .IsUnique();
        
        builder.ComplexProperty(o => o.DeliveryInfoSnapshotEntity, db =>
        {
            db.Property(d => d.DeliveryMethod)
                .HasColumnName(deliveryMethodColumnName)
                .HasConversion<int>()
                .IsRequired();

            db.Property(d => d.RecipientName)
                .HasColumnName(recipientNameColumnName)
                .HasMaxLength(DeliveryInfoSnapshot.MaxRecipientNameLength)
                .IsRequired();

            db.Property(d => d.RecipientPhoneNumber)
                .HasColumnName(recipientPhoneNumberColumnName)
                .IsRequired();

            db.Property(d => d.DeliveryPrice)
                .HasColumnName(deliveryPriceColumnName)
                .HasPrecision(18, 2)
                .IsRequired();

            db.Property(d => d.EstimatedDeliveryDateUtc)
                .HasColumnName(estimatedDeliveryDateUtcColumnName);

            db.Property(d => d.PickupPointCode)
                .HasColumnName(pickupPointCodeColumnName)
                .HasMaxLength(PickupPointCode.MaxLength);

            db.ComplexProperty(d => d.AddressEntity, ab =>
            {
                ab.Property(a => a.Country)
                    .HasColumnName(countryColumnName)
                    .HasMaxLength(Address.MaxCountryLength);

                ab.Property(a => a.City)
                    .HasColumnName(cityColumnName)
                    .HasMaxLength(Address.MaxCityLength);

                ab.Property(a => a.Street)
                    .HasColumnName(streetColumnName)
                    .HasMaxLength(Address.MaxStreetLength);

                ab.Property(a => a.PostalCode)
                    .HasColumnName(postalCodeColumnName)
                    .HasMaxLength(PostalCode.StandardPostalCodeLength);

                ab.Property(a => a.Region)
                    .HasColumnName(regionColumnName)
                    .HasMaxLength(Address.MaxRegionLength);

                ab.Property(a => a.Apartment)
                    .HasColumnName(apartmentColumnName)
                    .HasMaxLength(Address.MaxApartmentLength);

                ab.Property(a => a.AdditionalInfo)
                    .HasColumnName(additionalInfoColumnName)
                    .HasMaxLength(Address.MaxAdditionalInfoLength);
            });
        });

        builder.ComplexProperty(o => o.PaymentInfoSnapshotEntity, pd =>
            {
                pd.Property(p => p.PaymentProvider)
                    .HasColumnName(paymentProviderColumnName)
                    .HasConversion<int>()
                    .IsRequired();

                pd.Property(p => p.PaidAtUtc)
                    .HasColumnName(paidAtUtcColumnName)
                    .IsRequired();

                pd.Property(p => p.Currency)
                    .HasColumnName(currencyColumnName)
                    .HasMaxLength(PaymentInfoSnapshot.CurrencyLength)
                    .IsRequired();
                
            }
        );
        
        
    }
}
