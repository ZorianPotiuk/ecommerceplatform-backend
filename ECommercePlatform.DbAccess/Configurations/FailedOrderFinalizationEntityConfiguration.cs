using ECommercePlatform.DbAccess.Entities.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommercePlatform.DbAccess.Configurations;

public class FailedOrderFinalizationEntityConfiguration : IEntityTypeConfiguration<FailedOrderFinalizationEntity>
{
    public void Configure(EntityTypeBuilder<FailedOrderFinalizationEntity> builder)
    {
        const string pendingOrderJsonColumnName = "PendingOrderJson";
        const string failureDetailsJsonColumnName = "FailureDetailsJson";

        builder.ToTable(FailedOrderFinalizationEntity.TableName)
            .HasKey(x => x.Id);

        builder.Property(x => x.PendingOrderJson)
            .HasColumnName(pendingOrderJsonColumnName)
            .HasColumnType("jsonb")
            .IsRequired();

        builder.Property(x => x.FailureDetailsJson)
            .HasColumnName(failureDetailsJsonColumnName)
            .HasColumnType("jsonb")
            .IsRequired();
    }
}