using ECommercePlatform.Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ECommercePlatform.Logic.BackgroundServices;

public sealed class ProductReservationCleanupBackgroundService : BackgroundService
{
    private static readonly TimeSpan CleanupInterval = TimeSpan.FromMinutes(20);
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ProductReservationCleanupBackgroundService> _logger;

    public ProductReservationCleanupBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<ProductReservationCleanupBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Product reservation cleanup background service started.");

        using var timer = new PeriodicTimer(CleanupInterval);

        try
        {
            do
            {
                await RunCleanupSafelyAsync(stoppingToken);
            } 
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Product reservation cleanup background service standard shutdown.");
        }
    }

    private async Task RunCleanupSafelyAsync(CancellationToken ct)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IProductReservationRepository>();
            int deletedCount = await repository.DeleteExpiredAsync(ct);

            _logger.LogInformation(
                "Product reservation cleanup completed. Deleted reservations count: {DeletedCount}",
                deletedCount);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            _logger.LogInformation("Product reservation cleanup background service standard cancellation shutdown.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Product reservation cleanup failed.");
        }
    }
}