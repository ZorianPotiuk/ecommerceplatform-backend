using ECommercePlatform.Core.Models;
using ECommercePlatform.Logic.Dtos;

namespace ECommercePlatform.Logic.Services.Users;

public interface IUserService
{
    Task<ApplicationResultDto<Guid>> Create(UserCreateDto userCreateRequest, CancellationToken ct);
    Task<ApplicationResultDto<Guid>> SignIn(LoginDto request, CancellationToken ct);
    Task<ApplicationResultDto<Guid>> SignUp(SignUpDto signUpDto, CancellationToken ct);
    Task<ApplicationResultDto<List<User>>> GetUsers(CancellationToken ct);
    Task<ApplicationResultDto<Guid>> CloserUser(UserIdDto request, CancellationToken ct);
    Task<ApplicationResultDto<Guid>> OpenUser(UserIdDto request, CancellationToken ct);
    Task<ApplicationResultDto<Guid>> ChangeUserPassword(Guid userId, string password, CancellationToken ct);
    Task<ApplicationResultDto<List<User>>> GetUsersWithFilters(UsersFiltersDto request, CancellationToken ct);
    Task<ApplicationResultDto<Guid>> UpdateUser(UserUpdateDto userUpdateDto, CancellationToken ct);
}