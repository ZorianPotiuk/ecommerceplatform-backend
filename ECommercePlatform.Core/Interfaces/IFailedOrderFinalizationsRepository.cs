namespace ECommercePlatform.Core.Interfaces;

public interface IFailedOrderFinalizationsRepository
{
    Task AddAsync(
        string pendingOrderJson, string failureDetailsJson, CancellationToken ct = default);
}