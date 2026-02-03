using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Models;
using System.Text.RegularExpressions;

namespace ECommercePlatform.Core.ValueObjects
{
    public class PhoneNumber : ValueObject
    {
        public string Number {  get; }

        public static Result<PhoneNumber> Create(string rawNumber)
        {
            if (string.IsNullOrWhiteSpace(rawNumber))
                return Result.Failure<PhoneNumber>("Phone number is required");

            var normalized = Normalize(rawNumber);

            if (!normalized.StartsWith("+"))
                return Result.Failure<PhoneNumber>("Phone number must start with '+'");

            var digits = normalized[1..];

            if (!digits.All(char.IsDigit))
                return Result.Failure<PhoneNumber>("Phone number contains invalid characters");

            if (digits.Length < 8 || digits.Length > 15)
                return Result.Failure<PhoneNumber>("Phone number length is invalid");

            var validFormNumber = new PhoneNumber(normalized);

            return Result.Success(validFormNumber);
        }

        public override string ToString() => Number;

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Number;
        }

        private PhoneNumber(string number)
        {
            Number = number;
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
}