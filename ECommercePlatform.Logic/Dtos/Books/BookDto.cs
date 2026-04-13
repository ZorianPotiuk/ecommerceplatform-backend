namespace ECommercePlatform.Logic.Dtos;

public sealed record BookCreateDto
{
    public required ProductCreateDto Product { get; init; }
    public required BookDto Book { get; init; }
}

public sealed record BookDto
{
    public required string Author { get; init; }
    public required string[] Genres { get; init; }
    public required string Language { get; init; }
    public required ushort PublicationYear { get; init; }
    public required string Publisher { get; init; }
    public required int Pages { get; init; }
    public required string PrimaryIsbn { get; init; }
    public string? SecondaryIsbn { get; init; }
    public string? TranslationPublisher { get; init; }
    public string? OriginalLanguage { get; init; }
    public CreationYearDto? CreationYear { get; init; }
}

public sealed class CreationYearDto
{
    public ushort CreationYear { get; init; }
    public bool IsCreationYearBc { get; init; }
}