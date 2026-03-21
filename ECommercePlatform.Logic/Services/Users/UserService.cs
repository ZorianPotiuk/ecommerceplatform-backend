using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Logic.Dtos;
using ECommercePlatform.Logic.Enums;
using ECommercePlatform.Logic.Factories;
using ECommercePlatform.Logic.Helper;
using Microsoft.Extensions.Logging;

namespace ECommercePlatform.Logic.Services.Users;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UserService> _logger;

    public UserService(IUserRepository userRepository, ILogger<UserService> logger)
    {
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<ApplicationResultDto<Guid>> Create(UserCreateDto userCreateRequest, CancellationToken ct)
    {
        var user = await _userRepository.GetByEmailAsync(userCreateRequest.Email, ct);

        if (user is not null)
            return ApplicationResultDto<Guid>.Failure(ResultStatus.Conflict,
                ErrorResponseHelper.ToDictionary("email", "User with this email already exists"));

        var userResult = UserFactory.Create(userCreateRequest);

        if (userResult.IsFailure)
        {
            _logger.LogWarning("User creation failed due to validation errors.");

            return ApplicationResultDto<Guid>.Failure(ResultStatus.ValidationError,
                ErrorResponseHelper.ToDictionary(userResult.Error));
        }

        await _userRepository.AddAsync(userResult.Value, ct);

        _logger.LogInformation($"User {userResult.Value.Id} successful created");

        return ApplicationResultDto<Guid>.Success(userResult.Value.Id, ResultStatus.SuccessCreated);
    }

    public async Task<ApplicationResultDto<Guid>> Login(LoginDto request, CancellationToken ct)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email, ct);

        if (user?.PasswordHash == request.Password)
        {
            _logger.LogInformation($"User {user.Id} login successful");
            return ApplicationResultDto<Guid>.Success(user.Id, ResultStatus.SuccessOk);
        }
        else
        {
            _logger.LogWarning($"failed login with email {request.Email}.");
            return ApplicationResultDto<Guid>.Failure(ResultStatus.Unauthorized,
                ErrorResponseHelper.ToDictionary("general", "Invalid credentials"));
        }
    }

    public async Task<ApplicationResultDto<Guid>> SignUp(SignUpDto signUpDto, CancellationToken ct)
    {
        var userCreate = new UserCreateDto(
            signUpDto.Name,
            signUpDto.Surname,
            signUpDto.Email,
            signUpDto.Password,
            (int)Role.Customer,
            signUpDto.PhoneNumber,
            signUpDto.AddressDto);
        
        return await Create(userCreate, ct);
    }

}