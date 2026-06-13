namespace ECommercePlatform.Core.Contracts.Providers.Delivery;

public sealed record DeliveryConfirmationResponse(
    bool IsConfirmed,
    string? ExternalDeliveryId,
    DateTime? EstimatedDeliveryDateUtc,
    string? FailureCode,
    string? FailureMessage);