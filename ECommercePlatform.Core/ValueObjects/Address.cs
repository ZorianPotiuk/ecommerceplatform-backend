using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Results;

namespace ECommercePlatform.Core.ValueObjects;

public class Address : ValueObject
{
    public const int MaxCountryLength = 56;
    public const int MaxCityLength = 60;
    public const int MaxBuildingLength = 20;
    public const int MaxRegionLength = 60;
    public const int MaxApartmentLength = 20;
    public const int MaxAdditionalInfoLength = 300;

    public string Country { get; }
    public string City { get; }
    public string Building {  get; }
    public PostalCode PostalCode { get; }
    public string? Region { get; }
    public string? Apartment { get; }
    public string? AdditionalInfo { get; }

    public static Result<Address, IReadOnlyList<Error>> Create(
        string country, string city, string building, PostalCode postalCode,
        string? region, string? apartment, string? additionalInfo)
    {
        var errors = new ErrorList();

        country = country?.Trim() ?? string.Empty;
        ValidateRequired(country, MaxCountryLength, "address.country", nameof(country), errors);
        
        city = city?.Trim() ?? string.Empty;
        ValidateRequired(city, MaxCityLength, "address.city", nameof(city), errors);

        building = building?.Trim() ?? string.Empty;
        ValidateRequired(building, MaxBuildingLength, "address.building", nameof(building), errors);
        
        region = NormalizeOptional(region);
        ValidateOptional(region, MaxRegionLength, "address.region", nameof(region), errors);
        
        apartment = NormalizeOptional(apartment);
        ValidateOptional(apartment, MaxApartmentLength, "address.apartment", nameof(apartment), errors);
        
        additionalInfo = NormalizeOptional(additionalInfo);
        ValidateOptional(additionalInfo, MaxAdditionalInfoLength, "address.additional_info", nameof(additionalInfo), errors);

        if (postalCode is null)
            errors.Add(new Error("address.postal_code.empty", "Postal code can't be empty", nameof(postalCode)));

        if (errors.Any)
            return Result.Failure<Address, IReadOnlyList<Error>>(errors.Items);

        return Result.Success<Address, IReadOnlyList<Error>>(
            new Address(country, city, building, postalCode, region, apartment, additionalInfo));
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Country;
        yield return City;
        yield return Building;
        yield return PostalCode;              
        yield return Region ?? string.Empty;
        yield return Apartment ?? string.Empty;
        yield return AdditionalInfo ?? string.Empty;
    }

    private static void ValidateRequired(string value, int maxLen, string codePrefix, string field, ErrorList errors)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            errors.Add(new Error($"{codePrefix}.empty", "Value can't be empty", field));
            return; 
        }

        if (value.Length > maxLen)
            errors.Add(new Error($"{codePrefix}.too_long", $"Value length can't exceed {maxLen} characters", field));
    }

    private static void ValidateOptional(string? value, int maxLen, string codePrefix, string field, ErrorList errors)
    {
        if (value is null)
            return;

        if (value.Length > maxLen)
            errors.Add(new Error($"{codePrefix}.too_long", $"Value length can't exceed {maxLen} characters", field));
    }

    private static string? NormalizeOptional(string? value)
    {
        if (value is null)
            return null;

        var trimmed = value.Trim();
        return trimmed.Length == 0 ? null : trimmed;
    }

    private Address(
        string country , string city , string bilding , PostalCode postalCode ,
        string? region , string? apartment, string? additionalInfo)
    {
        Country = country;
        City = city;
        Building = bilding;
        PostalCode = postalCode;
        Region = region;
        Apartment = apartment;
        AdditionalInfo = additionalInfo;
    }

}
