using ECommercePlatform.Core.Models;

namespace ECommercePlatform.Logic.Auth;

public interface IJwtProvider
{
    string GenerateToken(User user);
}