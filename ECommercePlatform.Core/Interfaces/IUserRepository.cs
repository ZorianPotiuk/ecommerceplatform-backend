using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Filters;
using ECommercePlatform.Core.Models;

namespace ECommercePlatform.Core.Interfaces
{
    public interface IUserRepository
    {
        Task AddAsync(User user, CancellationToken ct = default);
        Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
        Task<List<User>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<List<User>> GetByFiltersAsync(UserFilters filters, CancellationToken ct = default);
        Task UpdateAsync(User user, CancellationToken ct = default);
        Task<bool> UpdatePasswordAsync(Guid userId, string newHashPassword, CancellationToken ct = default);
        Task<bool> CloseAsync(Guid userId, CancellationToken ct = default);
        Task<bool> OpenAsync(Guid userId , CancellationToken ct = default);
    }
}