namespace ECommercePlatform.Logic.Dtos;

public sealed record BookWithProductFiltersDto
{
    public BookFiltersDto? BookFilters { get; init; } 
    public ProductFiltersDto? ProductFilters { get; init; } 
}

public sealed record BookFiltersDto
{
    public string? Author { get; init; }
    public List<string>? Genres { get; init; }
    public string? Language { get; init; }
    public ushort? PublicationYear { get; init; }
    public bool? PublicationYearFrom { get; init; }
    public string? Publisher { get; init; }
    public string? TranslationPublisher { get; init; }
    public string? OriginalLanguage { get; init; }
    public ushort? CreationYear { get; init; }
    public bool? CreationYearFrom { get; init; }
}