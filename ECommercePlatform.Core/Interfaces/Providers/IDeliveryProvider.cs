using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Contracts.Providers.Delivery;

namespace ECommercePlatform.Core.Interfaces.Providers;

public interface IDeliveryProvider
{
    Task<Result<DeliveryPriceEstimateResponse>> EstimateDeliveryPrice
        (DeliveryPriceEstimateRequest request, CancellationToken ct = default);
    
    Task<Result<DeliveryConfirmationResponse>> ConfirmDelivery
        (DeliveryConfirmationRequest request, CancellationToken ct = default);
    
}