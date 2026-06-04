using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.DbAccess.Redis.DependencyInjectionConfiguration;
using ECommercePlatform.DbAccess.UnitOfWork;
using ECommercePlatform.DbAccess.UnitOfWork.Transactions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ECommercePlatform.DbAccess.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddDbAccess(this IServiceCollection services ,IConfiguration configuration )
    {
        services.AddDbContext<ECommerceStorePostgreDbContext>();

        services.AddScoped<PostgresUnitOfWork>();
        services.AddScoped<IAtomicOrderFinalization, PostgresAtomicOrderFinalization>();

        services.AddRedisAccess(configuration);
        
        return services;
    }
}