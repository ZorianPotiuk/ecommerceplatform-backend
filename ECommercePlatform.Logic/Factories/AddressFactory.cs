using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Results;
using ECommercePlatform.Core.ValueObjects;
using ECommercePlatform.Logic.Dtos;

namespace ECommercePlatform.Logic.Factories;

public static class AddressFactory
{
    public static Result<Address, IReadOnlyList<Error>> Create(AddressDto addressDto)
    {
        var postalCodeResult = PostalCode.Create(addressDto.PostalCode);
        
        if (postalCodeResult.IsFailure) return Result.Failure<Address,IReadOnlyList<Error>>([postalCodeResult.Error]);
        
        return Address.Create(
            country: addressDto.Country,
            city: addressDto.City,
            street: addressDto.Street,
            postalCode: postalCodeResult.Value,
            region: addressDto.Region,
            apartment: addressDto.Apartment,
            additionalInfo: addressDto.AdditionalInfo);
    }
}