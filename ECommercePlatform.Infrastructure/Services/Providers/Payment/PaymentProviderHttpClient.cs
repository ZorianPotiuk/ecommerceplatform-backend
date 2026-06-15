using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Contracts.Providers.Payment;
using ECommercePlatform.Core.Interfaces.Providers;
using Microsoft.Extensions.Logging;
using ECommercePlatform.Infrastructure.Helpers;

namespace ECommercePlatform.Infrastructure.Services.Providers.Payment;

public sealed class PaymentProviderHttpClient : IPaymentProvider
{
    private const string PaymentSessionEndpoint = "/api/payment/sessions";
    private const string ProviderName = "Fake payment provider";
    
    private readonly HttpClient _httpClient;
    private readonly ILogger<PaymentProviderHttpClient> _logger;

    public PaymentProviderHttpClient(HttpClient httpClient, ILogger<PaymentProviderHttpClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public Task<Result<CreatePaymentSessionResponse>> CreatePaymentSessionAsync(
        CreatePaymentSessionRequest request, CancellationToken ct = default) 
        => HttpClientHelper
            .PostAndReadJsonAsync<CreatePaymentSessionRequest, CreatePaymentSessionResponse>(
                providerName: ProviderName,
                endpoint: PaymentSessionEndpoint,
                logger: _logger,
                httpClient: _httpClient,
                request: request,
                ct: ct);
        
    
}