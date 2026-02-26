using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Results;

namespace ECommercePlatform.Core.ValueObjects;

public class BookYear : ValueObject
{
    public const string BeforeCommonEraSufix = "BCE";
    private const char Separator = '_';

    public string Value { get; }

    public static Result<BookYear, Error> Create(int year, bool isBeforeCommonEra)
    {
        if (year < 0)
            Result.Failure<BookYear, Error>(new Error(Code: "book_year.negative", Message: "Year must be a non-negative number"));

        if (year > DateTime.Now.Year)
            Result.Failure<BookYear, Error>(new Error(Code: "book_year.in_future", Message: "Year can't be greater than the present year"));

        var serializedYear = Serialize(year, isBeforeCommonEra);

        var result = new BookYear(serializedYear);

        return Result.Success<BookYear, Error>(result);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public static (int Year, bool IsBeforeCommonEra) Deserialize(string serializedYear)
    {
        var parts = serializedYear.Split(Separator);

        if (parts.Length is < 1 or > 2) throw new FormatException($"{nameof(BookYear)} invalid format to {nameof(Deserialize)}");

        var isBeforeCommonEra = false;

        if (parts.Length == 2)
        {
            if (!string.Equals(parts[1], BeforeCommonEraSufix, StringComparison.OrdinalIgnoreCase))
                throw new FormatException($"{nameof(BookYear)} invalid BCE suffix in {nameof(Deserialize)}");

            isBeforeCommonEra = true;
        }

        return (int.Parse(parts[0]), isBeforeCommonEra);
    }

    private static string Serialize(int year, bool isBeforeCommonEra)
    {
        if (isBeforeCommonEra)
        {
            return $"{year}{Separator}{BeforeCommonEraSufix}";
        }
        else return year.ToString();
    }

    private BookYear(string year)
    {
        Value = year;
    }
}
