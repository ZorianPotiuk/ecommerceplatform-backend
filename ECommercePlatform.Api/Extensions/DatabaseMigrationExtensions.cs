using ECommercePlatform.DbAccess;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.Api.Extensions;

public static class DatabaseMigrationExtensions
{
    public static async Task ApplyDatabaseMigrationsAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();

        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        var dbContext = scope.ServiceProvider.GetRequiredService<ECommerceStorePostgreDbContext>();

        try
        {
            logger.LogInformation("Applying database migrations.");

            await dbContext.Database.MigrateAsync();

            logger.LogInformation("Database migrations applied successfully.");
        }
        catch (Exception exception)
        {
            logger.LogCritical(exception, "Database migration failed. Application startup aborted.");

            throw;
        }
    }
}