using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Results;
using ECommercePlatform.Core.ValueObjects;

namespace ECommercePlatform.Core.Models;

public class Book
{
    public const int MaxAuthorLength = 50;
    public const int MaxGenreLength = 15;
    public const int MaxLanguageLength = 12;
    public const int MaxPublisherLength = 25;
    public const int MaxPages = 10000;

    public Guid Id { get; }
    public string Author { get; }
    public IReadOnlyCollection<string> Genres => _genres;
    public string Language { get; }
    public BookYear PublicationYear { get; }
    public string Publisher { get; }
    public int Pages { get; }
    public ISBN PrimaryIsbn { get; }
    public ISBN? SecondaryIsbn { get; }
    public string? TranslationPublisher { get; }
    public string? OriginalLanguage { get; }
    public BookYear? CreationYear { get; }

    private string[] _genres;

    public static Result<Book, IReadOnlyList<Error>> Create
        (Guid id, string author, string[] genres, string language, BookYear publicationYear,
        string publisher, int pages, ISBN primaryIsbn, ISBN? secondaryIsbn, string? translationPublisher, string? originalLanguage,
        BookYear? creationYear)
    {
        var errors = new ErrorList();

        ValidateAuthor(author, errors);

        var normalizedGenres = NormalizeGenres(genres);

        ValidateGenres(normalizedGenres, errors);

        ValidateLanguage(language, errors);

        ValidatePublisher(publisher, errors);

        ValidatePages(pages, errors);

        ValidateIsbns(primaryIsbn, errors, secondaryIsbn);

        if (id == Guid.Empty)
            errors.Add(new Error(Code: "book.id.empty", Message: "id is required"));

        if (translationPublisher is not null)
            ValidatePublisher(translationPublisher, errors);

        if (originalLanguage is not null)
            ValidateLanguage(originalLanguage, errors);

        if (publicationYear is null)
            errors.Add(new Error(Code: "order.publication_year.empty", Message: "publicationYear  is required", Field: nameof(publicationYear)));

        if (errors.Any)
            return Result.Failure<Book, IReadOnlyList<Error>>(errors.Items);

        var genresCopy = genres.ToArray();

        var book = new Book(id, author, genresCopy, language,
            publicationYear, publisher, pages, primaryIsbn, secondaryIsbn, translationPublisher,
            originalLanguage, creationYear);

        return Result.Success<Book, IReadOnlyList<Error>>(book);

    }

    private static void ValidateIsbns(ISBN primaryIsbn, ErrorList errors, ISBN? secondaryIsbn)
    {
        if (primaryIsbn.Value is null)
            errors.Add(new Error(Code: "book.author.primaryisbn", Message: "PrimaryIsbn is required", Field: nameof (primaryIsbn)));

        if (secondaryIsbn is not null)
        {
            if (primaryIsbn.Value.Length == secondaryIsbn.Value.Length)
                errors.Add(new Error(Code: "book.author.isbns", Message: "Book can't have two ISBNs of the same length"));
        }
    }

    private static void ValidateAuthor(string author, ErrorList errors)
    {
        if (string.IsNullOrEmpty(author))
            errors.Add(new Error(Code: "book.author.empty", Message: "author can't be empty", Field: nameof(author)));

        if (author.Length > MaxAuthorLength)
            errors.Add(new Error(Code: "book.author.too_long", Message: $"author length can't exceed {MaxAuthorLength} characters", Field: nameof(author)));

    }

    private static void ValidateGenres(string[] genres, ErrorList errors)
    {
        if (genres is null || genres.Length == 0)
        {
            errors.Add(new Error("book.genres.empty", "genres can't be empty", nameof(genres)));
            return;
        }

        for (int i = 0; i < genres.Length; i++)
        {
            var genre = genres[i];

            if (string.IsNullOrWhiteSpace(genre))
            {
                errors.Add(new Error($"book.genres.item_{i}_empty", $"genre at index {i} can't be empty", nameof(genres)));
                continue;
            }

            var trimmed = genre.Trim();

            if (trimmed.Length > MaxGenreLength)
                errors.Add(new Error("book.genres.too_long", $"genre '{trimmed}' length can't exceed {MaxGenreLength} characters", nameof(genres)));
        }
    }

    private static string[] NormalizeGenres(string[] genres)
    {
        return genres
            .Where(g => !string.IsNullOrWhiteSpace(g))
            .Select(g => g.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    private static void ValidateLanguage(string language, ErrorList errors)
    {
        if (string.IsNullOrWhiteSpace(language))
            errors.Add(new Error("book.language.empty", "language can't be empty", nameof(language)));

        if (language.Trim().Length > MaxLanguageLength)
            errors.Add(new Error("book.language.too_long", $"language length can't exceed {MaxLanguageLength} characters", nameof(language)));
    }

    private static void ValidatePublisher(string publisher, ErrorList errors)
    {
        if (string.IsNullOrWhiteSpace(publisher))
            errors.Add(new Error("book.publisher.empty", "publisher can't be empty", nameof(publisher)));

        if (publisher.Trim().Length > MaxPublisherLength)
            errors.Add(new Error("book.publisher.too_long", $"publisher length can't exceed {MaxPublisherLength} characters", nameof(publisher)));
    }

    private static void ValidatePages(int pages, ErrorList errors)
    {
        if (pages <= 0)
            errors.Add(new Error("book.pages.non_positive", "pages must be greater than 0", nameof(pages)));

        if (pages > MaxPages)
            errors.Add(new Error("book.pages.too_large", $"pages can't exceed {MaxPages}", nameof(pages)));
    }

    private Book
        (Guid id, string author, string[] genres, string language, BookYear publicationYear,
        string publisher, int pages, ISBN primaryIsbn, ISBN? secondaryIsbn, string? translationPublisher, string? originalLanguage,
        BookYear? creationYear)
    {
        Id = id;
        Author = author;
        _genres = genres;
        Language = language;
        PublicationYear = publicationYear;
        Publisher = publisher;
        Pages = pages;
        PrimaryIsbn = primaryIsbn;
        SecondaryIsbn = secondaryIsbn;
        TranslationPublisher = translationPublisher;
        OriginalLanguage = originalLanguage;
        CreationYear = creationYear;
    }

}
