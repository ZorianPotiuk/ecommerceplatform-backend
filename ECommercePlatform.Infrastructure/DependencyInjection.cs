using ECommercePlatform.Infrastructure.Abstractions.Payments;
using ECommercePlatform.Infrastructure.Services.Payments.Security.CallbackHmac;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ECommercePlatform.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<PaymentCallbackHmacOptions>(
            configuration.GetSection(PaymentCallbackHmacOptions.SectionName));

        services.AddScoped<IPaymentCallbackHmacSecurityService, PaymentCallbackHmacSecurityService>();

        return services;
    }
}