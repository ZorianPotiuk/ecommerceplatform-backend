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

    public async Task<ApplicationResultDto<Guid>> CreateUser(UserDto userRequest, CancellationToken ct)
    {
        var userResult = UserFactory.Create(userRequest);

        if (userResult.IsFailure)
        {
            _logger.LogWarning("User creation failed due to validation errors.");

            return ApplicationResultDto<Guid>.Failure(ResultStatus.ValidationError, ErrorResponseHelper.ToDictionary(userResult.Error));
        }

        try
        {
            await _userRepository.AddAsync(userResult.Value, ct);

            _logger.LogInformation($"User  {userResult.Value.Id} successeful created");

            return ApplicationResultDto<Guid>.Success(userResult.Value.Id, ResultStatus.SuccessCreated);
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Unexpected error occurred while creating user.");

            return ApplicationResultDto<Guid>.Failure(
            ResultStatus.ServerError,
            ErrorResponseHelper.ToDictionary("general", "Something went wrong. Please try again later."));
        }
    }
}
