using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Core.Models;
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

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        var userEntity = await _context.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(u => u.Email == email, ct);

        if (userEntity is { } us)
            return us.ToDomain();
        else return null;
    }

}
