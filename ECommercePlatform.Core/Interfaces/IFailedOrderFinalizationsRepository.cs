namespace ECommercePlatform.Core.Interfaces;

public interface IFailedOrderFinalizationsRepository
{
    Task AddAsync(string pendingOrderJson, string failureDetailsJson, CancellationToken ct = default);

    Task<IReadOnlyList<string>> GetAllJsonAsync(CancellationToken ct = default);

    Task<string?> GetByIdJsonAsync(Guid id, CancellationToken ct = default);

    Task<bool> DeleteByIdAsync(Guid id, CancellationToken ct = default);
}