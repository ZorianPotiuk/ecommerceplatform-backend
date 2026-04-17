using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.ValueObjects;
using ECommercePlatform.DbAccess.Entities.Main;
using ECommercePlatform.DbAccess.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommercePlatform.DbAccess.Configurations;

internal class UserEntityConfiguration : IEntityTypeConfiguration<UserEntity>
{
    public void Configure(EntityTypeBuilder<UserEntity> builder)
    {
        const string countryColumnName = "DeliveryAddress_Country";
        const string cityColumnName = "DeliveryAddress_City";
        const string streetColumnName = "DeliveryAddress_Street";
        const string postalCodeColumnName = "DeliveryAddress_PostalCode";
        const string regionColumnName = "DeliveryAddress_Region";
        const string apartmentColumnName = "DeliveryAddress_Apartment";
        const string additionalInfoColumnName = "DeliveryAddress_AdditionalInfo";
        const string userRoleColumnName = "UserRole";

        builder.ToTable(UserEntity.TableName, tb =>
           {
               tb.HasAllowedEnumValues<UserEntity, Role>(userRoleColumnName);
               tb.HasCheckConstraint(
                    "CK_Users_DeliveryAddress_Consistency",
                    $@"
                    (
                        ""{countryColumnName}"" IS NULL AND
                        ""{cityColumnName}"" IS NULL AND
                        ""{streetColumnName}"" IS NULL AND
                        ""{postalCodeColumnName}"" IS NULL AND
                        ""{regionColumnName}"" IS NULL AND
                        ""{apartmentColumnName}"" IS NULL AND
                        ""{additionalInfoColumnName}"" IS NULL
                    )
                    OR
                    (
                        ""{countryColumnName}"" IS NOT NULL AND
                        ""{cityColumnName}"" IS NOT NULL AND
                        ""{streetColumnName}"" IS NOT NULL AND
                        ""{postalCodeColumnName}"" IS NOT NULL AND
                        length(""{postalCodeColumnName}"") = {PostalCode.StandardPostalCodeLength}
                    )");
           }
        ).HasKey(u => u.Id);

        builder.Property(u => u.Name)
            .HasMaxLength(User.MaxUserNamePartLength)
            .IsRequired();

        builder.Property(u => u.Surname)
            .HasMaxLength(User.MaxUserNamePartLength)
            .IsRequired();

        builder.Property(u => u.Email)
            .HasMaxLength(User.MaxEmailLength)
            .IsRequired();

        builder.HasIndex(u => u.Email)
            .IsUnique();

        builder.Property(u => u.PasswordHash)
            .IsRequired();

        builder.Property(u => u.PhoneNumber)
            .IsRequired();

        builder.Property(u => u.UserRole)
            .HasColumnName(userRoleColumnName)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(u => u.IsActive)
            .IsRequired();

        builder.ComplexProperty(u => u.DeliveryAddressEntity, ab =>
        {
            ab.Property(a => a.Country)
                          .HasColumnName(countryColumnName)
                          .HasMaxLength(Address.MaxCountryLength)
                          .IsRequired();

            ab.Property(a => a.City)
                          .HasColumnName(cityColumnName)
                          .HasMaxLength(Address.MaxCityLength)
                          .IsRequired();

            ab.Property(a => a.Street)
                          .HasColumnName(streetColumnName)
                          .HasMaxLength(Address.MaxStreetLength)
                          .IsRequired();

            ab.Property(a => a.PostalCode)
                          .HasColumnName(postalCodeColumnName)
                          .HasMaxLength(PostalCode.StandardPostalCodeLength)
                          .IsRequired();

            ab.Property(a => a.Region)
                          .HasColumnName(regionColumnName)
                          .HasMaxLength(Address.MaxRegionLength);

            ab.Property(a => a.Apartment)
                          .HasColumnName(apartmentColumnName)
                          .HasMaxLength(Address.MaxApartmentLength);

            ab.Property(a => a.AdditionalInfo)
                          .HasColumnName(additionalInfoColumnName)
                          .HasMaxLength(Address.MaxAdditionalInfoLength);

        }
        );
    }
}
