using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.DbAccess.UnitOfWork;
using ECommercePlatform.DbAccess.UnitOfWork.Transactions;
using Microsoft.Extensions.DependencyInjection;

namespace ECommercePlatform.DbAccess.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddDbAccess(this IServiceCollection services)
    {
        services.AddDbContext<ECommerceStorePostgreDbContext>();

        services.AddScoped<PostgresUnitOfWork>();
        services.AddScoped<IAtomicOrderFinalization, PostgresAtomicOrderFinalization>();

        return services;
    }
}