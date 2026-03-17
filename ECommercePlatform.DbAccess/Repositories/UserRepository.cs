using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Core.Models;
using ECommercePlatform.DbAccess.Mappings;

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

}
