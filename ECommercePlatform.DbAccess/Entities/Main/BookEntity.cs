using ECommercePlatform.DbAccess.Entities.Auxiliary;

namespace ECommercePlatform.DbAccess.Entities.Main;

public sealed class BookEntity
{
    public const string TableName = "Books";

    public Guid Id { get; set; }
    public string Author { get; set; } = null!;
    public string Language { get; set; } = null!;
    public int PublicationYear { get; set; } 
    public string Publisher { get; set; } = null!;
    public int Pages { get; set; }
    public string PrimaryIsbn { get; set; } = null!;
    public string? SecondaryIsbn { get; set; }
    public string? TranslationPublisher { get; set; }
    public string? OriginalLanguage { get; set; }
    public int? CreationYear { get; set; }
    public ICollection<BookGenreEntity> GenresEntity { get; set; } = new List<BookGenreEntity>();

    public ProductEntity ProductEntity { get; set; } = null!;
}