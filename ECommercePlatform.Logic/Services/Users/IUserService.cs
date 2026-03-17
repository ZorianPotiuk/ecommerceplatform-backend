using ECommercePlatform.Logic.Dtos;

namespace ECommercePlatform.Logic.Services.Users;

public interface IUserService
{
    Task<string> CreateUser(UserDto userRequest, CancellationToken ct);
}