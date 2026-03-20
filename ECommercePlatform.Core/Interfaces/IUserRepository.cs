using ECommercePlatform.Core.Models;

namespace ECommercePlatform.Core.Interfaces
{
    public interface IUserRepository
    {
        Task AddAsync(User user, CancellationToken ct = default);
        
        Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    }
}