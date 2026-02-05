using CSharpFunctionalExtensions;
using System.Text.RegularExpressions;

namespace ECommercePlatform.Core.ValueObjects;

public class PostalCode : ValueObject
{
    public const int StandardPostalCodeLength = 6;
    public const int SeparetorIndex = 2;
    public string Code { get; }

    public static Result<PostalCode> Create(string rawCode)
    {
        if (string.IsNullOrWhiteSpace(rawCode))
            return Result.Failure<PostalCode>("postal code is required");

        var normalizedCode = Normalize(rawCode);

        if (normalizedCode.Length != StandardPostalCodeLength)
            return Result.Failure<PostalCode>("invalid length of postal code");
        
        if (!IsValidForm(normalizedCode))
            return Result.Failure<PostalCode>("invalid postal code form");

        var validFormPostalCode = new PostalCode(normalizedCode);
        
        return Result.Success(validFormPostalCode);
    }

    public override string ToString() => Code;

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Code;
    }

    private PostalCode(string code)
    {
        Code = code;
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

        const string pattern = @"^[-0-9]+$";

        if (!Regex.IsMatch(pattern,code))
            return false;

        return true;
    }
}