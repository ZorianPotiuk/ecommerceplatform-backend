using ECommercePlatform.Logic.Dtos;

namespace ECommercePlatform.Logic.Services.Users
{
    public interface IUserService
    {
        Task<ApplicationResultDto<Guid>> CreateUser(UserDto userRequest, CancellationToken ct);
    }
}