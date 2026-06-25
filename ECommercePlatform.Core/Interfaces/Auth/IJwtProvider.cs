using ECommercePlatform.Core.Models;

namespace ECommercePlatform.Core.Interfaces.Auth;

public interface IJwtProvider
{
    string GenerateToken(User user);
}