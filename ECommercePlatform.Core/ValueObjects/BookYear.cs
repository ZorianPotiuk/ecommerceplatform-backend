using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Results;

namespace ECommercePlatform.Core.ValueObjects;

public class BookYear : ValueObject
{
    public int Year { get; }
    public bool IsBeforeCommonEra { get; }

    internal int SignedYear => IsBeforeCommonEra ? -Year : Year;

    public static Result<BookYear, Error> Create(int year, bool isBeforeCommonEra)
    {
        if (year <= 0)
            return Result.Failure<BookYear, Error>(
                new Error("book_year.invalid", "Year must be greater than zero"));

        if (!isBeforeCommonEra && year > DateTime.UtcNow.Year)
            return Result.Failure<BookYear, Error>(
                new Error("book_year.in_future", "Year can't be greater than the present year"));

        return Result.Success<BookYear, Error>(new BookYear(year, isBeforeCommonEra));
    }

    internal static Result<BookYear, Error> CreateFromSignedYear(int signedYear)
    {
        if (signedYear == 0)
            return Result.Failure<BookYear, Error>(
                new Error("book_year.zero", "Year zero is not allowed"));

        var normalizedYear = NormalizeFromSignedYear(signedYear);

        return Create(normalizedYear.year,normalizedYear.isBeforeCommonEra);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Year;
        yield return IsBeforeCommonEra;
    }

    private static (int year, bool isBeforeCommonEra) NormalizeFromSignedYear(int signedYear) 
    {
        return signedYear < 0
            ? (-signedYear, true)
            : (signedYear, false);
    }

    private BookYear(int year, bool isBeforeCommonEra)
    {
        Year = year;
        IsBeforeCommonEra = isBeforeCommonEra;
    }


}

