using ECommercePlatform.Logic.Services.Orders;
using Microsoft.Extensions.DependencyInjection;

namespace ECommercePlatform.Logic;

public static class DependencyInjection
{
    public static IServiceCollection ApplicationInjection(this IServiceCollection services)
    {
        services.AddScoped<ICheckoutFacade,CheckoutFacade>();

        services.AddScoped<IPaymentFinalizationFacade, PaymentFinalizationFacade>();
        
        services.AddScoped<IOrderService, OrderService>();
        
        return services;
    }
}