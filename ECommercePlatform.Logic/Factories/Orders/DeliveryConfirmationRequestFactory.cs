using ECommercePlatform.Core.Contracts.Providers.Delivery;
using ECommercePlatform.Core.Models;

namespace ECommercePlatform.Logic.Factories.Orders;

internal static class DeliveryConfirmationRequestFactory
{
    public static DeliveryConfirmationRequest Create(Order order)
    {
        return new DeliveryConfirmationRequest(
            OrderId: order.Id,
            DeliveryMethod: order.DeliveryInfoSnapshot.DeliveryMethod.ToString(),
            RecipientName: order.DeliveryInfoSnapshot.RecipientName,
            RecipientPhone: order.DeliveryInfoSnapshot.RecipientPhoneNumber.Value,
            Country: order.DeliveryInfoSnapshot.Address?.Country,
            City: order.DeliveryInfoSnapshot.Address?.City,
            Region: order.DeliveryInfoSnapshot.Address?.Region,
            PostalCode: order.DeliveryInfoSnapshot.Address?.PostalCode.Value,
            Building: order.DeliveryInfoSnapshot.Address?.Street,
            Apartment: order.DeliveryInfoSnapshot.Address?.Apartment,
            AdditionalInfo: order.DeliveryInfoSnapshot.Address?.AdditionalInfo,
            PickupPointCode: order.DeliveryInfoSnapshot.PickupPointCode?.Value,
            DeliveryProviderReference: "ECommercePlatform");
    }
}