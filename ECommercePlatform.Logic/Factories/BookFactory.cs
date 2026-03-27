using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.Results;
using ECommercePlatform.Core.ValueObjects;
using ECommercePlatform.Logic.Dtos;

namespace ECommercePlatform.Logic.Factories;

public static class BookFactory
{
    public static Result<Book, IReadOnlyList<Error>> Create(Guid id, BookDto dto)
    {
        var errors = new ErrorList();

        var primaryIsbnResult = ISBN.Create(dto.PrimaryIsbn);

        if (primaryIsbnResult.IsFailure)
            errors.Add(primaryIsbnResult.Error);

        var publicationYearResult = BookYear.Create(dto.PublicationYear, false);

        if (publicationYearResult.IsFailure)
            errors.Add(publicationYearResult.Error);

        ISBN? secondaryIsbn = null;

        if (dto.SecondaryIsbn is not null)
        {
            var secondaryIsbnResult = ISBN.Create(dto.SecondaryIsbn);

            if (secondaryIsbnResult.IsFailure)
                errors.Add(secondaryIsbnResult.Error);
            else
                secondaryIsbn = secondaryIsbnResult.Value;
        }

        BookYear? creationYear = null;
        if (dto.CreationYear is not null)
        {
            var creationYearResult = BookYear.Create(dto.CreationYear.CreationYear,
                dto.CreationYear.IsCreationYearBc);

            if (creationYearResult.IsFailure)
                errors.Add(creationYearResult.Error);
            else
                creationYear = creationYearResult.Value;
        }

        if (errors.Any)
            return Result.Failure<Book, IReadOnlyList<Error>>(errors.Items);

        return Book.Create(
            id: id,
            author: dto.Author,
            genres: dto.Genres,
            language: dto.Language,
            publicationYear: publicationYearResult.Value,
            publisher: dto.Publisher,
            pages: dto.Pages,
            primaryIsbn: primaryIsbnResult.Value,
            secondaryIsbn: secondaryIsbn,
            translationPublisher: dto.TranslationPublisher,
            originalLanguage: dto.OriginalLanguage,
            creationYear: creationYear);
    }

    public static Result<Book, IReadOnlyList<Error>> BuildUpdated(Book bookToUpdate, BookUpdateDto dto)
    {
        var errors = new ErrorList();

        if (bookToUpdate is null)
        {
            errors.Add(new Error("BookUpdate.Book.Null", "Book to update cannot be null."));
            return Result.Failure<Book, IReadOnlyList<Error>>(errors.Items);
        }

        if (dto is null)
        {
            errors.Add(new Error("BookUpdate.Dto.Null", "Book update dto cannot be null."));
            return Result.Failure<Book, IReadOnlyList<Error>>(errors.Items);
        }

        var publicationYear = BuildPublicationYear(bookToUpdate.PublicationYear, dto.PublicationYear, errors);
        
        var primaryIsbn = BuildPrimaryIsbn(bookToUpdate.PrimaryIsbn, dto.PrimaryIsbn, errors);
        
        var secondaryIsbn = BuildSecondaryIsbn(bookToUpdate.SecondaryIsbn, dto.UpdateSecondaryIsbn, 
            dto.SecondaryIsbn, errors);
        
        var creationYear = BuildCreationYear( bookToUpdate.CreationYear, dto.UpdateCreationYear,
            dto.CreationYear, dto.IsCreationYearBc, errors);

        if (errors.Any)
            return Result.Failure<Book, IReadOnlyList<Error>>(errors.Items);

        return Book.Create(
            id: bookToUpdate.Id,
            author: dto.Author ?? bookToUpdate.Author,
            genres: bookToUpdate.Genres.ToArray(),
            language: dto.Language ?? bookToUpdate.Language,
            publicationYear: publicationYear,
            publisher: dto.Publisher ?? bookToUpdate.Publisher,
            pages: dto.Pages ?? bookToUpdate.Pages,
            primaryIsbn: primaryIsbn,
            secondaryIsbn: secondaryIsbn,
            translationPublisher: dto.UpdateTranslationPublisher ? 
                dto.TranslationPublisher : bookToUpdate.TranslationPublisher,
            originalLanguage: dto.UpdateOriginalLanguage ? 
                dto.OriginalLanguage : bookToUpdate.OriginalLanguage,
            creationYear: creationYear);
    }

    private static BookYear BuildPublicationYear( BookYear currentPublicationYear,
        int? newPublicationYear, ErrorList errors)
    {
        if (!newPublicationYear.HasValue)
            return currentPublicationYear;

        var result = BookYear.Create(newPublicationYear.Value, false);

        if (result.IsFailure)
        {
            errors.Add(result.Error);
            return currentPublicationYear;
        }

        return result.Value;
    }

    private static ISBN BuildPrimaryIsbn(ISBN currentPrimaryIsbn, string? newPrimaryIsbn, ErrorList errors)
    {
        if (newPrimaryIsbn is null)
            return currentPrimaryIsbn;

        var result = ISBN.Create(newPrimaryIsbn);

        if (result.IsFailure)
        {
            errors.Add(result.Error);
            return currentPrimaryIsbn;
        }

        return result.Value;
    }

    private static ISBN? BuildSecondaryIsbn(ISBN? currentSecondaryIsbn, bool updateSecondaryIsbn,
        string? newSecondaryIsbn, ErrorList errors)
    {
        if (!updateSecondaryIsbn)
            return currentSecondaryIsbn;

        if (newSecondaryIsbn is null)
            return null;

        var result = ISBN.Create(newSecondaryIsbn);

        if (result.IsFailure)
        {
            errors.Add(result.Error);
            return currentSecondaryIsbn;
        }

        return result.Value;
    }

    private static BookYear? BuildCreationYear(BookYear? currentCreationYear, bool updateCreationYear,
        int? newCreationYear, bool? isCreationYearBc, ErrorList errors)
    {
        if (!updateCreationYear)
            return currentCreationYear;

        if (!newCreationYear.HasValue)
            return null;

        var result = BookYear.Create(newCreationYear.Value, isCreationYearBc!.Value);

        if (result.IsFailure)
        {
            errors.Add(result.Error);
            return currentCreationYear;
        }

        return result.Value;
    }
}