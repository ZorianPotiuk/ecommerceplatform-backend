using ECommercePlatform.Core.Filters;
using ECommercePlatform.Logic.Dtos;

namespace ECommercePlatform.Logic.Mappers;

public static class BookFiltersMapping
{
    public static BookFilters ToFilters(BookFiltersDto dto)
    {
        return new BookFilters
        {
            Author = dto.Author,
            Genres = dto.Genres,
            Language = dto.Language,
            PublicationYear = dto.PublicationYear,
            PublicationYearFrom = dto.PublicationYearFrom,
            Publisher = dto.Publisher,
            TranslationPublisher = dto.TranslationPublisher,
            OriginalLanguage = dto.OriginalLanguage,
            CreationYear = dto.CreationYear,
            CreationYearFrom = dto.CreationYearFrom
        };
    }
}