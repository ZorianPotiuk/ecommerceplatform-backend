namespace ECommercePlatform.Core.Interfaces;

public interface IProductImageStorageService
{
    Task<string> SaveAsync(Stream fileStream, string fileName, CancellationToken ct);
    Task DeleteAsync(string imagePath, CancellationToken ct);
}