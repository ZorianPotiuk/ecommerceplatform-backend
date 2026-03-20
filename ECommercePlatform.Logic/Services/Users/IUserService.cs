using ECommercePlatform.Logic.Dtos;

namespace ECommercePlatform.Logic.Services.Users;

public interface IUserService
{
    Task<ApplicationResultDto<Guid>> Create(UserDto userRequest, CancellationToken ct);
    Task<ApplicationResultDto<Guid>> Login(LoginDto request, CancellationToken ct);
}