using ECommercePlatform.Api.Bootstrap;

namespace ECommercePlatform.Api.Extensions;

public static class DemoDataSeedExtensions
{
    public static async Task SeedDemoDataAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();

        var seeder = scope.ServiceProvider.GetRequiredService<DemoDataSeeder>();

        await seeder.SeedAsync();
    }
}