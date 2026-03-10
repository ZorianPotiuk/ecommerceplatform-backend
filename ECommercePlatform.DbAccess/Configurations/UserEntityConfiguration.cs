using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.ValueObjects;
using ECommercePlatform.DbAccess.Entities.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommercePlatform.DbAccess.Configurations;

internal class UserEntityConfiguration : IEntityTypeConfiguration<UserEntity>
{
    public void Configure(EntityTypeBuilder<UserEntity> builder)
    {
        const string postalCode = "PostalCode";

        builder.ToTable(UserEntity.TableName, t =>
           {
               t.HasCheckConstraint(
                   "CK_Users_PostalCode_Length",
                   $"\"{postalCode}\" IS NULL OR length(\"{postalCode}\") = {PostalCode.StandardPostalCodeLength}"
                   );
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
            .HasConversion<int>()
            .IsRequired();

        builder.ComplexProperty(u => u.DeliveryAddressEntity , addressBuilder => 
        {
            addressBuilder.Property(a => a.Country)
                          .HasColumnName("Country")
                          .HasMaxLength(Address.MaxCountryLength)
                          .IsRequired();

            addressBuilder.Property(a => a.City)
                          .HasColumnName("City")
                          .HasMaxLength(Address.MaxCityLength)
                          .IsRequired();

            addressBuilder.Property(a => a.Building)
                          .HasColumnName("Building")
                          .HasMaxLength(Address.MaxBuildingLength)
                          .IsRequired();

            addressBuilder.Property(a => a.PostalCode)
                          .HasColumnName(postalCode)
                          .HasMaxLength(PostalCode.StandardPostalCodeLength)
                          .IsRequired();

            addressBuilder.Property(a => a.Region)
                          .HasColumnName("Region")
                          .HasMaxLength(Address.MaxRegionLength);

            addressBuilder.Property(a => a.Apartment)
                          .HasColumnName("Apartment")
                          .HasMaxLength(Address.MaxApartmentLength);

            addressBuilder.Property(a => a.AdditionalInfo)
                          .HasColumnName("AdditionalInfo")
                          .HasMaxLength(Address.MaxAdditionalInfoLength);
            
        }
        );
    }
}
