using ECommercePlatform.Core.Models;
using ECommercePlatform.Logic.Dtos;

namespace ECommercePlatform.Logic.Services.Users;

public interface IUserService
{
    Task<ApplicationResultDto<Guid>> Create(UserCreateDto userCreateRequest, CancellationToken ct);
    Task<ApplicationResultDto<string>> SignIn(LoginDto request, CancellationToken ct);
    Task<ApplicationResultDto<Guid>> SignUp(SignUpDto signUpDto, CancellationToken ct);
    Task<ApplicationResultDto<List<User>>> GetUsers(CancellationToken ct);
    Task<ApplicationResultDto<Guid>> CloserUser(IdDto request, CancellationToken ct);
    Task<ApplicationResultDto<Guid>> OpenUser(IdDto request, CancellationToken ct);
    Task<ApplicationResultDto<Guid>> UpdateUserPassword(Guid userId, string password, CancellationToken ct);
    Task<ApplicationResultDto<Guid>> UpdateCurrentUserPassword(PasswordChangeDto dto,CancellationToken ct);
    Task<ApplicationResultDto<List<User>>> GetUsersWithFilters(UsersFiltersDto request, CancellationToken ct);
    Task<ApplicationResultDto<Guid>> UpdateUser(UserUpdateDto userUpdateDto, CancellationToken ct);
}