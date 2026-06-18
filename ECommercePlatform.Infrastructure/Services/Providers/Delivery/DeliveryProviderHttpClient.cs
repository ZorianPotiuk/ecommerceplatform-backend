using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Contracts.Providers.Delivery;
using ECommercePlatform.Core.Interfaces.Providers;
using Microsoft.Extensions.Logging;
using ECommercePlatform.Infrastructure.Helpers;

namespace ECommercePlatform.Infrastructure.Services.Providers.Delivery;

public class DeliveryProviderHttpClient : IDeliveryProvider
{
    private const string DeliveryPriceEstimateEndpoint = "/api/delivery/price-estimate";
    private const string DeliveryConfirmationEndpoint = "/api/delivery/confirm";
    private const string ProviderName = "Fake delivery provider";
    
    private readonly HttpClient _httpClient;
    private readonly ILogger<DeliveryProviderHttpClient> _logger;

    public DeliveryProviderHttpClient(HttpClient httpClient, ILogger<DeliveryProviderHttpClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }


    public Task<Result<DeliveryPriceEstimateResponse>> EstimateDeliveryPrice(DeliveryPriceEstimateRequest request,
        CancellationToken ct = default)
        => HttpClientHelper
            .PostAndReadJsonAsync<DeliveryPriceEstimateRequest, DeliveryPriceEstimateResponse>(
                providerName: ProviderName,
                endpoint: DeliveryPriceEstimateEndpoint,
                logger: _logger,
                httpClient: _httpClient,
                request: request,
                ct: ct);

    public Task<Result<DeliveryConfirmationResponse>> ConfirmDelivery(DeliveryConfirmationRequest request, CancellationToken ct = default)
        => HttpClientHelper
            .PostAndReadJsonAsync<DeliveryConfirmationRequest,DeliveryConfirmationResponse>(
                providerName: ProviderName,
                endpoint: DeliveryConfirmationEndpoint,
                logger: _logger,
                httpClient: _httpClient,
                request: request,
                ct: ct);
}