using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Results;
using System.Text.RegularExpressions;

namespace ECommercePlatform.Core.ValueObjects;

public class PostalCode : ValueObject
{
    public const int StandardPostalCodeLength = 6;
    public const int SeparetorIndex = 2;

    public string Value { get; }

    public static Result<PostalCode, IReadOnlyList<Error>> Create(string rawCode)
    {
        var errors = new ErrorList();

        if (string.IsNullOrWhiteSpace(rawCode))
        {
            errors.Add(new Error(Code: "postal_code.empty", Message: "Postal code is required"));
            return Result.Failure<PostalCode, IReadOnlyList<Error>>(errors.Items);
        }

        var normalizedCode = Normalize(rawCode);

        if (normalizedCode.Length != StandardPostalCodeLength)
            errors.Add(new Error(Code: "postal_code.invalid_length", Message: $"Postal code length must be {StandardPostalCodeLength} characters"));

        if (!IsValidForm(normalizedCode))
            errors.Add(new Error(Code: "postal_code.invalid_format", Message: "Invalid postal code format"));

        if (errors.Any)
            return Result.Failure<PostalCode, IReadOnlyList<Error>>(errors.Items);

        var validFormPostalCode = new PostalCode(normalizedCode);

        return Result.Success<PostalCode, IReadOnlyList<Error>>(validFormPostalCode);
    }

    public override string ToString() => Value;

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    private PostalCode(string code)
    {
        Value = code;
    }

    private static string Normalize(string rawCode)
    {
        return rawCode
            .Trim()
            .Replace(" ", "");
    }

    private static bool IsValidForm(string code)
    {
        var separator = code[SeparetorIndex];
        
        if (separator != '-')
            return false;

        const string pattern = @"^[0-9-]+$";

        if (!Regex.IsMatch(code,pattern))
            return false;

        return true;
    }
}