using ECommercePlatform.Core.Models;
using ECommercePlatform.DbAccess.Entities.Auxiliary;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommercePlatform.DbAccess.Configurations;

internal class BookGenreEntityConfiguration : IEntityTypeConfiguration<BookGenreEntity>
{
    public void Configure(EntityTypeBuilder<BookGenreEntity> builder)
    {
        builder.ToTable(BookGenreEntity.TableName);

        builder.HasKey(ck => new { ck.BookId, ck.Genre });

        builder.Property(bg => bg.Genre)
            .HasMaxLength(Book.MaxGenreLength)
            .IsRequired();

        builder.HasOne(bg => bg.BookEntity)
            .WithMany(b => b.GenresEntity)
            .HasForeignKey(bg => bg.BookId)
            .OnDelete(DeleteBehavior.Cascade);
    }

}
