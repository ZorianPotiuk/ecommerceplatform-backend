using CSharpFunctionalExtensions;
using ECommercePlatform.Core.PersistenceModels.PendingOrders;
using ECommercePlatform.Core.Results;
using ECommercePlatform.Core.ValueObjects;

namespace ECommercePlatform.Logic.Factories.Orders;

public static class DeliveryInfoSnapshotFactory
{
    public static Result<DeliveryInfoSnapshot, IReadOnlyList<Error>> Create(PendingOrderDeliveryJson deliveryJson)
    {
        var errors = new ErrorList();

        var phoneResult = PhoneNumber.Create(deliveryJson.RecipientPhoneNumber);

        if (phoneResult.IsFailure)
            errors.Add(phoneResult.Error);

        Address? address = null;
        PickupPointCode? pickupPointCode = null;

        if (deliveryJson.Address is not null)
        {
            var addressResult = AddressFactory.Create(deliveryJson.Address);

            if (addressResult.IsSuccess)
                address = addressResult.Value;
            else
                errors.AddRange(addressResult.Error);

        }
        
        if (deliveryJson.PickupPointCode is not null)
        {
            var pickupPointCodeResult = PickupPointCode.Create(deliveryJson.PickupPointCode);
            
            if (pickupPointCodeResult.IsSuccess)
                pickupPointCode = pickupPointCodeResult.Value;
            else
                errors.Add(pickupPointCodeResult.Error);
        }

        if (errors.Any)
            return Result.Failure<DeliveryInfoSnapshot, IReadOnlyList<Error>>(errors.Items);

        return DeliveryInfoSnapshot.Create(
            deliveryMethod: deliveryJson.DeliveryMethod,
            recipientName: deliveryJson.RecipientName,
            recipientPhoneNumber: phoneResult.Value,
            deliveryPrice: deliveryJson.DeliveryPrice,
            estimatedDeliveryDateUtc: deliveryJson.EstimatedDeliveryDateUtc,
            address: address,
            pickupPointCode: pickupPointCode);
    }
}