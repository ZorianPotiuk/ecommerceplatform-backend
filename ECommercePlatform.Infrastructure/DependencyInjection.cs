using ECommercePlatform.Core.Interfaces.Providers;
using ECommercePlatform.Infrastructure.Abstractions.Payments;
using ECommercePlatform.Infrastructure.Services.Payments.Security.CallbackHmac;
using ECommercePlatform.Infrastructure.Services.Providers.Delivery;
using ECommercePlatform.Infrastructure.Services.Providers.Payment;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ECommercePlatform.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<PaymentCallbackHmacOptions>(
            configuration.GetSection(PaymentCallbackHmacOptions.SectionName));

        services.AddHttpClient<IPaymentProvider, PaymentProviderHttpClient>(client =>
        {
            client.BaseAddress = GetRequiredUri(configuration, "Providers:Payment:BaseUrl");
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        services.AddHttpClient<IDeliveryProvider, DeliveryProviderHttpClient>(client =>
        {
            client.BaseAddress = GetRequiredUri(configuration, "Providers:Delivery:BaseUrl");
            client.Timeout = TimeSpan.FromSeconds(10);
        });
        
        services.AddScoped<IPaymentCallbackHmacSecurityService, PaymentCallbackHmacSecurityService>();

        return services;
    }
    
    private static Uri GetRequiredUri(IConfiguration configuration, string key)
    {
        var value = configuration[key];

        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException($"Configuration value '{key}' is required.");

        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri))
            throw new InvalidOperationException($"Configuration value '{key}' must be a valid absolute URL.");

        return uri;
    }
}