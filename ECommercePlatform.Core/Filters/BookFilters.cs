namespace ECommercePlatform.Core.Filters;

public sealed class BookFilters
{
    public string? Author { get; set; }
    public List<string>? Genres { get; set; }
    public string? Language { get; set; }
    public int? PublicationYear { get; set; }
    public bool? PublicationYearFrom { get; set; }
    public string? Publisher { get; set; }
    public string? TranslationPublisher { get; set; }
    public string? OriginalLanguage { get; set; }
    public int? CreationYear { get; set; }
    public bool? CreationYearFrom { get; set; }
}