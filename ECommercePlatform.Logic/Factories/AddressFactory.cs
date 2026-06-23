using CSharpFunctionalExtensions;
using ECommercePlatform.Core.PersistenceModels.PendingOrders;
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
    
    public static Result<Address, IReadOnlyList<Error>> Create(PendingOrderAddressJson addressJson)
    {
        var postalCodeResult = PostalCode.Create(addressJson.PostalCode);

        if (postalCodeResult.IsFailure)
            return Result.Failure<Address, IReadOnlyList<Error>>([postalCodeResult.Error]);

        return Address.Create(
            country: addressJson.Country,
            city: addressJson.City,
            street: addressJson.Street,
            postalCode: postalCodeResult.Value,
            region: addressJson.Region,
            apartment: addressJson.Apartment,
            additionalInfo: addressJson.AdditionalInfo);
    }
}