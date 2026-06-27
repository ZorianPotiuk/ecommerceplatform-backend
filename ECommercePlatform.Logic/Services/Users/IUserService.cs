using ECommercePlatform.Core.Models;
using ECommercePlatform.Logic.Dtos;
using ECommercePlatform.Logic.Dtos.Response;

namespace ECommercePlatform.Logic.Services.Users;

public interface IUserService
{
    Task<ApplicationResultDto<Guid>> Create(UserCreateDto userCreateRequest, CancellationToken ct);
    Task<ApplicationResultDto<string>> SignIn(LoginDto request, CancellationToken ct);
    Task<ApplicationResultDto<Guid>> SignUp(SignUpDto signUpDto, CancellationToken ct);
    Task<ApplicationResultDto<List<UserResponseDto>>> GetUsers(CancellationToken ct);
    Task<ApplicationResultDto<Guid>> UpdateUserStatus(IdDto request, bool newStatus, CancellationToken ct);
    Task<ApplicationResultDto<Guid>> UpdateUserPassword(Guid changerId, Guid userId, string password, CancellationToken ct);
    Task<ApplicationResultDto<Guid>> UpdateCurrentUserPassword(PasswordChangeDto dto,CancellationToken ct);
    Task<ApplicationResultDto<List<UserResponseDto>>> GetUsersWithFilters(UsersFiltersDto request, CancellationToken ct);
    Task<ApplicationResultDto<Guid>> UpdateUser(UserUpdateDto userUpdateDto, CancellationToken ct);
    Task<ApplicationResultDto<UserResponseDto>> GetMyProfile(Guid userId, CancellationToken ct);
}