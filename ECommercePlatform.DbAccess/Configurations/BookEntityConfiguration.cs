using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.ValueObjects;
using ECommercePlatform.DbAccess.Entities.Main;
using ECommercePlatform.DbAccess.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommercePlatform.DbAccess.Configurations;

internal class BookEntityConfiguration : IEntityTypeConfiguration<BookEntity>
{
    public void Configure(EntityTypeBuilder<BookEntity> builder)
    {
        const string secondaryIsbnColumnName = "SecondaryIsbn";
        const string publicationYearColumnName = "PublicationYear";
        const string creationYearColumnName = "CreationYear";
        const string primaryIsbnColumnName = "PrimaryIsbn";
        const string pagesColumnName = "Pages";
        
        const int minPages = 1;

        string isbnAllowedValues = $"{ISBN.Isbn10Length}, {ISBN.Isbn13Length}";

        builder.ToTable(BookEntity.TableName, tb =>
        {
            tb.HasMinValue(pagesColumnName, minPages);

            tb.HasCheckConstraint(
                "CK_Books_Isbn_Consistency",
                $@"
                (
                    char_length(""{primaryIsbnColumnName}"") IN ({isbnAllowedValues})
                )
                AND
                (
                    ""{secondaryIsbnColumnName}"" IS NULL
                    OR char_length(""{secondaryIsbnColumnName}"") IN ({isbnAllowedValues})
                )
                AND
                (
                    ""{secondaryIsbnColumnName}"" IS NULL
                    OR char_length(""{primaryIsbnColumnName}"") <> char_length(""{secondaryIsbnColumnName}"")
                )");

            tb.HasCheckConstraint(
               $"CK_Books_{publicationYearColumnName}_Consistency",
               $@" ""{publicationYearColumnName}"" <> 0");

            tb.HasCheckConstraint(
               $"CK_Books_{creationYearColumnName}_Consistency",
               $@"(""{creationYearColumnName}"") IS NULL OR (""{creationYearColumnName}"") <> 0");
        });

        builder.HasKey(p => p.Id);

        builder.Property(b => b.Author)
            .HasMaxLength(Book.MaxAuthorLength)
            .IsRequired();

        builder.Property(b => b.Language)
            .HasMaxLength(Book.MaxLanguageLength)
            .IsRequired();

        builder.Property(b => b.PublicationYear)
            .HasColumnName(publicationYearColumnName)
            .IsRequired();

        builder.Property(b => b.Publisher)
             .HasMaxLength(Book.MaxPublisherLength)
             .IsRequired();

        builder.Property(b => b.Pages)
             .HasColumnName(pagesColumnName)
             .IsRequired();

        builder.Property(b => b.PrimaryIsbn)
             .HasColumnName(primaryIsbnColumnName)
             .IsRequired();

        builder.Property(b => b.SecondaryIsbn)
            .HasColumnName(secondaryIsbnColumnName);

        builder.Property(b => b.TranslationPublisher)
            .HasMaxLength(Book.MaxPublisherLength);

        builder.Property(b => b.OriginalLanguage)
            .HasMaxLength(Book.MaxLanguageLength);

        builder.Property(b => b.CreationYear)
            .HasColumnName(creationYearColumnName);

        builder.HasMany(b => b.GenresEntity)
                .WithOne(bg => bg.BookEntity);

        builder.HasOne(b => b.ProductEntity)
                .WithOne()
                .HasForeignKey<BookEntity>(b => b.Id)
                .OnDelete(DeleteBehavior.Cascade);
    }
}
