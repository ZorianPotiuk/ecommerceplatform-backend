using ECommercePlatform.Core.Exceptions;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.ValueObjects;
using ECommercePlatform.DbAccess.Entities.Auxiliary;
using ECommercePlatform.DbAccess.Entities.Main;

namespace ECommercePlatform.DbAccess.Mappings;

public static class BookMappings
{
    public static BookEntity ToEntity(this Book model)
    {
        if (model == null) throw new ArgumentNullException(nameof(model));

        var bookEntity = new BookEntity
        {
            Id = model.Id,
            Author = model.Author,
            Language = model.Language,
            PublicationYear = model.PublicationYear.Value,
            Publisher = model.Publisher,
            Pages = model.Pages,
            PrimaryIsbn = model.PrimaryIsbn.Value,
            SecondaryIsbn = model.SecondaryIsbn?.Value,
            TranslationPublisher = model.TranslationPublisher,
            OriginalLanguage = model.OriginalLanguage,
            CreationYear = model.CreationYear?.Value,
        };
        var ganres = model.Genres
                .Select(g => new BookGenreEntity
                {
                    BookId = model.Id,
                    Genre = g,
                    BookEntity = bookEntity
                })
                .ToList();
        bookEntity.GenresEntity = ganres;

        return bookEntity;
    }

    public static Book ToDomain(this BookEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var primaryIsbn = CreateIsbnOrThrow(entity.PrimaryIsbn);

        ISBN? secondaryIsbn = null;
        if (entity.SecondaryIsbn is not null)
            secondaryIsbn = CreateIsbnOrThrow(entity.SecondaryIsbn);

        var publicationYear = CreateBookYearOrThrow(entity.PublicationYear);

        BookYear? creationYear = null;
        if (entity.CreationYear is not null)
            creationYear = CreateBookYearOrThrow(entity.CreationYear);

        var genres = entity.GenresEntity?
            .Select(x => x.Genre)
            .ToArray() ?? Array.Empty<string>();

        var bookResult = Book.Create(
            entity.Id,
            entity.Author,
            genres,
            entity.Language,
            publicationYear,
            entity.Publisher,
            entity.Pages,
            primaryIsbn,
            secondaryIsbn,
            entity.TranslationPublisher,
            entity.OriginalLanguage,
            creationYear);

        if (bookResult.IsFailure)
            throw new InvalidStoredDataException(nameof(Book), bookResult.Error, entity.Id);

        return bookResult.Value;
    }

    private static ISBN CreateIsbnOrThrow(string raw)
    {
        var result = ISBN.Create(raw);

        if (result.IsFailure)
            throw new InvalidStoredValueException(nameof(ISBN), [result.Error]);

        return result.Value;
    }

    private static BookYear CreateBookYearOrThrow(string serializedYear)
    {

        var deserializedBook = BookYear.Deserialize(serializedYear);

        var result = BookYear.Create(deserializedBook.Year, deserializedBook.IsBeforeCommonEra);

        if (result.IsFailure)
            throw new InvalidStoredValueException(nameof(BookYear), [result.Error]);

        return result.Value;
    }
}