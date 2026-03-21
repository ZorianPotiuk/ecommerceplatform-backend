using ECommercePlatform.Logic.Dtos;

namespace ECommercePlatform.Logic.Services.Users;

public interface IUserService
{
    Task<ApplicationResultDto<Guid>> Create(UserCreateDto userCreateRequest, CancellationToken ct);
    
    Task<ApplicationResultDto<Guid>> Login(LoginDto request, CancellationToken ct);

    Task<ApplicationResultDto<Guid>> SignUp(SignUpDto signUpDto, CancellationToken ct);
}