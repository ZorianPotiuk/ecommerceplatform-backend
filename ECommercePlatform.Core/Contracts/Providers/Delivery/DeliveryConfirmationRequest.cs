namespace ECommercePlatform.Core.Contracts.Providers.Delivery;

public sealed record DeliveryConfirmationRequest(
    Guid OrderId,
    string DeliveryMethod,
    string RecipientName,
    string RecipientPhone,
    string? Country,
    string? City,
    string? Region,
    string? PostalCode,
    string? Building,
    string? Apartment,
    string? AdditionalInfo,
    string? PickupPointCode, 
    string? DeliveryProviderReference);