using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Results;
using System.Text.RegularExpressions;

namespace ECommercePlatform.Core.ValueObjects;

public class PhoneNumber : ValueObject
{
    public string Value {  get; }

    public static Result<PhoneNumber, IReadOnlyList<Error>> Create(string rawNumber)
    {
        var errors = new ErrorList();

        if (string.IsNullOrWhiteSpace(rawNumber))
        {
            errors.Add(new Error(Code: "phone_number.empty", Message: "Phone number is required"));
            return Result.Failure<PhoneNumber, IReadOnlyList<Error>>(errors.Items);
        }

        var normalizedNumber = Normalize(rawNumber);

        const string PhonePattern = @"^\+[0-9]{8,15}$";

        if (!Regex.IsMatch(normalizedNumber, PhonePattern))
            errors.Add(new Error(Code: "phone_number.invalid_format",Message: "Phone number must match format +XXXXXXXX (8-15 digits)"));

        if (errors.Any)
            return Result.Failure<PhoneNumber, IReadOnlyList<Error>>(errors.Items);

        var validFormNumber = new PhoneNumber(normalizedNumber);

        return Result.Success<PhoneNumber, IReadOnlyList<Error>>(validFormNumber);
    }

    public override string ToString() => Value;

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    private PhoneNumber(string number)
    {
        Value = number;
    }

    private static string Normalize(string value)
    {
        return value
            .Trim()
            .Replace(" ", "")
            .Replace("-", "")
            .Replace("(", "")
            .Replace(")", "");
    }

}