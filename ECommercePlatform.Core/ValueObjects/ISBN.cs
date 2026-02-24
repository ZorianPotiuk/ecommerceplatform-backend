using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Results;


namespace ECommercePlatform.Core.ValueObjects;

public class ISBN : ValueObject
{
    public const int Isbn10Length = 10;
    public const int Isbn13Length = 13;

    public string Value { get; }

    public static Result<ISBN, Error> Create(string rawIsbn)
    {
        if (string.IsNullOrWhiteSpace(rawIsbn))
            return Result.Failure<ISBN, Error>(new Error(Code: "isbn.empty", Message: "ISBN is required"));

        var normalizedIsbn = Normalize(rawIsbn);

        bool ValidationIsbnStatus;

        if (normalizedIsbn.Length == Isbn10Length)
        {
            if (!IsAllDigits(normalizedIsbn.AsSpan(0,normalizedIsbn.Length - 1)))
                return Result.Failure<ISBN, Error>(new Error(Code: "isbn.10_invalid_format", Message: $"ISBN_10 contains illegal characters"));

            var normalizedCheckDigit = Isbn10CheckDigitNormalize(normalizedIsbn[^1]);

            if (normalizedCheckDigit == -1) 
                return Result.Failure<ISBN, Error>(new Error(Code: "isbn.10_invalid_check_digit", Message: $"Check digit can be at range 0-9 or 'x' if 10"));
            
            ValidationIsbnStatus = IsIsbn10Valid(normalizedIsbn, normalizedCheckDigit);

        }
        else if (normalizedIsbn.Length == Isbn13Length)
        {
            if (!IsAllDigits(normalizedIsbn))
                return Result.Failure<ISBN, Error>(new Error(Code: "isbn.13_invalid_format", Message: $"ISBN_13 contains illegal characters"));

            ValidationIsbnStatus = IsIsbn13Valid(normalizedIsbn);
        }
        else return Result.Failure<ISBN, Error>(new Error(Code: "isbn.invalid_length", Message: $"ISBN length can be only {Isbn10Length} or {Isbn13Length}"));

        if (!ValidationIsbnStatus)
            return Result.Failure<ISBN, Error>(new Error("isbn.invalid_checksum", "ISBN checksum does not match the check digit"));

        var isbn = new ISBN(normalizedIsbn);

        return Result.Success<ISBN, Error>(isbn);
    }

    private static string Normalize(string rawIsbn)
    => rawIsbn.Trim()
            .Replace(" ", "")
            .Replace("-", "");

    private ISBN(string isbn)
    {
        Value = isbn;
    }

    private static bool IsIsbn10Valid(string isbn , int checkDigit)
    {
        int sum = 0;

        for (int i = 0; i < isbn.Length - 1; i++)
        {
            int dig = isbn[i] - '0';

            sum += dig * (10 - i);
        }
        return ((sum + checkDigit) % 11) == 0;
    }

    private static int Isbn10CheckDigitNormalize(char checkDigit)
    {
        if (checkDigit is 'x' or 'X')
            return 10;

        int d = checkDigit - '0';
        if ((uint)d <= 9) return d;

        return -1;
    }

    private static bool IsIsbn13Valid(string isbn)
    {
        int sum = 0;
        int checkDigit = isbn[^1] - '0';

        for (int i = 0; i < isbn.Length - 1; i++)
        {
            int digit = isbn[i] - '0';
            sum += (i % 2 == 0) ? digit : digit * 3;
        }
        
        return (sum + checkDigit) % 10 == 0; 
    }

    private static bool IsAllDigits(ReadOnlySpan<char> s)
    {
        for (int i = 0; i < s.Length; i++)
        {
            int d = s[i] - '0';
            if ((uint)d > 9) return false;
        }
        return true;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}