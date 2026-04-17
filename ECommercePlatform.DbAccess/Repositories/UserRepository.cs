using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Filters;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Core.Models;
using ECommercePlatform.DbAccess.Extensions;
using ECommercePlatform.DbAccess.Mappings;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DbAccess.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ECommerceStorePostgreDbContext _context;

    public UserRepository(ECommerceStorePostgreDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(User user, CancellationToken ct = default)
    {
        var userEntity = user.ToEntity();

        await _context.Users.AddAsync(userEntity, ct);

        await _context.SaveChangesAsync(ct);
    }
    
    public async Task<List<User>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var products = await _context.Users
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return products.Select(p => p.ToDomain()).ToList();
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        var userEntity = await _context.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(u => u.Email == email, ct);

        return userEntity?.ToDomain();
    }
    
    public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var userEntity = await _context.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(u => u.Id == id, ct);

        return userEntity?.ToDomain();
    }
    
    public async Task<List<User>> GetByFiltersAsync(UserFilters filters,CancellationToken ct = default)
    {
        var userEntities = await _context.Users
            .AsNoTracking()
            .ApplyFilters(filters)
            .ToListAsync(ct);

        return userEntities.Select(p => p.ToDomain()).ToList();
    }

    public async Task UpdateAsync(User user, CancellationToken ct = default)
    {
        var userEntity = user.ToEntity();
        
        await _context.Users
            .Where(u => u.Id == userEntity.Id)
            .ExecuteUpdateAsync(u => u 
                .SetProperty(p => p.Name , userEntity.Name )
                .SetProperty(p => p.Surname , userEntity.Surname )
                .SetProperty(p => p.Email , userEntity.Email )
                .SetProperty(p => p.PhoneNumber , userEntity.PhoneNumber )
                .SetProperty(p => p.DeliveryAddressEntity , userEntity.DeliveryAddressEntity ) , 
                ct);
    }
    
    public async Task<bool> UpdatePasswordAsync(Guid userId , string newHashPassword, CancellationToken ct = default)
    {
        var affectedRows = await _context.Users
            .Where(u => u.Id == userId)
            .ExecuteUpdateAsync(u =>
                u.SetProperty(p => p.PasswordHash, newHashPassword), ct);
        
        return affectedRows > 0;
    }

    public async Task<bool> CloseAsync(Guid userId, CancellationToken ct = default)
    {
        var affectedRows = await _context.Users
            .Where(u => u.Id == userId)
            .ExecuteUpdateAsync(u =>
                u.SetProperty(p => p.UserRole, Role.InActive), ct);

        return affectedRows > 0;
    }
    
    public async Task<bool> OpenAsync(Guid userId , CancellationToken ct = default)
    {
        var affectedRows = await _context.Users
            .Where(u => u.Id == userId)
            .ExecuteUpdateAsync(u =>
                u.SetProperty(p => p.UserRole, Role.Customer), ct);

        return affectedRows > 0;
    }

}
