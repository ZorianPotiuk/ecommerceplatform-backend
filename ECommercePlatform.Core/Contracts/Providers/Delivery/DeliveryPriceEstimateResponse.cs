namespace ECommercePlatform.Core.Contracts.Providers.Delivery;

public sealed record DeliveryPriceEstimateResponse(
    decimal DeliveryPrice,
    string? DeliveryProviderReference,
    DateTime? EstimatedDeliveryDateUtc,
    string? FailureMessage);