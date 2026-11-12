using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.DbAccess;
using ECommercePlatform.DbAccess.DependencyInjection;
using ECommercePlatform.DbAccess.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ECommercePlatform.IntegrationTests.Fixtures;

public sealed class IntegrationTestFixture
{
    public IServiceProvider ServiceProvider { get; }

    public IntegrationTestFixture()
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.Test.json", optional: false)
            .Build();

        var services = new ServiceCollection();

        services.AddSingleton<IConfiguration>(configuration);
        
        services.AddScoped<IProductRepository, ProductRepository>();
        
        services.AddScoped<IUserRepository, UserRepository>();

        services.AddScoped<IOrderRepository, OrderRepository>();

        services.AddScoped<IProductReservationRepository, ProductReservationRepository>();

        services.AddLogging(builder =>
        {
            builder.AddConsole();
        });
        
        services.AddDbAccess(configuration);

        ServiceProvider = services.BuildServiceProvider();
    }

    public IServiceScope CreateScope()
    {
        return ServiceProvider.CreateScope();
    }
}