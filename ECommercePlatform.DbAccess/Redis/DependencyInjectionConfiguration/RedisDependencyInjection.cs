using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.DbAccess.Redis.Repositories;
using ECommercePlatform.DbAccess.Redis.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace ECommercePlatform.DbAccess.Redis.DependencyInjectionConfiguration;

public static class RedisDependencyInjection
{
    public static IServiceCollection AddRedisAccess(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Redis");

        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Redis connection string is missing.");

        services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(connectionString));

        services.AddScoped<IPendingOrderRepository, RedisPendingOrderRepository>();

        services.AddScoped<IItemsRehydrationService, ItemsRehydrationService>();
        
        return services;
    }
}