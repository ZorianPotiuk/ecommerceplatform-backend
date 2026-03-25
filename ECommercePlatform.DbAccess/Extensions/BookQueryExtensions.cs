using ECommercePlatform.Core.Filters;
using ECommercePlatform.DbAccess.Entities.Main;

namespace ECommercePlatform.DbAccess.Extensions;

public static class BookQueryExtensions
{
    public static IQueryable<BookEntity> ApplyFilters(this IQueryable<BookEntity> query, BookFilters filters)
    {
        if (filters.Author is not null)
            query = query.Where(b => b.Author == filters.Author);

        if (filters.Language is not null)
            query = query.Where(b => b.Language == filters.Language);

        if (filters.Publisher is not null)
            query = query.Where(b => b.Publisher == filters.Publisher);

        if (filters.TranslationPublisher is not null)
            query = query.Where(b => b.TranslationPublisher == filters.TranslationPublisher);

        if (filters.OriginalLanguage is not null)
            query = query.Where(b => b.OriginalLanguage == filters.OriginalLanguage);

        if (filters is { PublicationYear: not null, PublicationYearFrom: not null })
        {
            query = filters.PublicationYearFrom.Value
                ? query.Where(b => b.PublicationYear >= filters.PublicationYear.Value)
                : query.Where(b => b.PublicationYear <= filters.PublicationYear.Value);
        }

        if (filters is { CreationYear: not null, CreationYearFrom: not null })
        {
            query = filters.CreationYearFrom.Value
                ? query.Where(b => b.CreationYear.HasValue && b.CreationYear.Value >= filters.CreationYear.Value)
                : query.Where(b => b.CreationYear.HasValue && b.CreationYear.Value <= filters.CreationYear.Value);
        }

        if (filters.Genres is not null && filters.Genres.Count > 0)
        {
            foreach (var genre in filters.Genres)
            {
                query = query.Where(b => b.GenresEntity.Any(g => g.Genre == genre));
            }
        }

        return query;
    }
}