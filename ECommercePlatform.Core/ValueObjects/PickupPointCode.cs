using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Results;
using System.Text.RegularExpressions;

namespace ECommercePlatform.Core.ValueObjects;

public class PickupPointCode : ValueObject
{
    public const int MaxLength = 60;

    public string Value { get; }

    public static Result<PickupPointCode, Error> Create(string rawCode)
    {
        if (string.IsNullOrWhiteSpace(rawCode))
            return Result.Failure<PickupPointCode, Error>(new Error(Code: "pickup_point_code.empty", Message: "Pickup point code is required"));

        var code = rawCode.Trim();

        if (code.Length > MaxLength)
            return Result.Failure<PickupPointCode, Error>(new Error(Code: "pickup_point_code.too_long", Message: $"Pickup point code can't exceed {MaxLength} characters"));

        const string pattern = @"^[A-Za-z0-9_-]+$";
        if (!Regex.IsMatch(code, pattern))
            return Result.Failure<PickupPointCode, Error>(new Error(Code: "pickup_point_code.invalid_format", Message: "Pickup point code contains invalid characters"));

        return Result.Success<PickupPointCode, Error>(new PickupPointCode(code));
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    private PickupPointCode(string value)
    {
        Value = value;
    }
}
