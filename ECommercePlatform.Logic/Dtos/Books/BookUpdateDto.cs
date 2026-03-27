namespace ECommercePlatform.Logic.Dtos;

public sealed record BookUpdateDto
{
    public Guid BookId { get; init; }

    public string? Author { get; init; }
    public string? Language { get; init; }
    public int? PublicationYear { get; init; }
    public string? Publisher { get; init; }
    public int? Pages { get; init; }
    public string? PrimaryIsbn { get; init; }

    public bool UpdateSecondaryIsbn { get; init; }
    public string? SecondaryIsbn { get; init; }

    public bool UpdateTranslationPublisher { get; init; }
    public string? TranslationPublisher { get; init; }

    public bool UpdateOriginalLanguage { get; init; }
    public string? OriginalLanguage { get; init; }

    public bool UpdateCreationYear { get; init; }
    public int? CreationYear { get; init; }
    public bool? IsCreationYearBc { get; init; }
}