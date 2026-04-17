using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.Results;
using ECommercePlatform.Logic.Auth;
using ECommercePlatform.Logic.Dtos;
using ECommercePlatform.Logic.Enums;
using ECommercePlatform.Logic.Factories;
using ECommercePlatform.Logic.Helper;
using ECommercePlatform.Logic.Mappers;
using Microsoft.Extensions.Logging;

namespace ECommercePlatform.Logic.Services.Users;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UserService> _logger;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtProvider _jwtProvider;

    public UserService(IUserRepository userRepository, ILogger<UserService> logger ,
        IPasswordHasher passwordHasher , IJwtProvider jwtProvider)
    {
        _userRepository = userRepository;
        _logger = logger;
        _passwordHasher = passwordHasher;
        _jwtProvider = jwtProvider;
    }

    public async Task<ApplicationResultDto<Guid>> Create(UserCreateDto userCreateRequest, CancellationToken ct)
    {
        var user = await _userRepository.GetByEmailAsync(userCreateRequest.Email, ct);

        if (user is not null)
            return ApplicationResultDto<Guid>.Failure(ResultStatus.Conflict,
                ErrorResponseHelper.ToDictionary("email", "User with this email already exists"));

        userCreateRequest = userCreateRequest with { Password = _passwordHasher.Generate(userCreateRequest.Password) };
        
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

    public async Task<ApplicationResultDto<string>> SignIn(LoginDto request, CancellationToken ct)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email, ct);

        if (user is not null 
            && _passwordHasher.Verify(request.Password, user.PasswordHash) 
            && user.UserRole != Role.InActive)
        {
            _logger.LogInformation($"User {user.Id} login successful");

            var token = _jwtProvider.GenerateToken(user);
            
            return ApplicationResultDto<string>.Success(token, ResultStatus.SuccessOk);
        }
        else
        {
            _logger.LogWarning($"failed login with email {request.Email}.");
            return ApplicationResultDto<string>.Failure(ResultStatus.Unauthorized,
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

        var result = await Create(userCreate, ct);

        return result.IsSuccess ?
            ApplicationResultDto<Guid>.SuccessNoContent() : result ;

    }

    public async Task<ApplicationResultDto<List<User>>> GetUsers(CancellationToken ct)
    {
        var users = await _userRepository.GetAllAsync(ct);
        
        _logger.LogInformation("get all users");
        
        return users.Count == 0 ?
            ApplicationResultDto<List<User>>.SuccessNoContent() :
            ApplicationResultDto<List<User>>.Success(users,ResultStatus.SuccessOk);
    }

    public async Task<ApplicationResultDto<Guid>> CloserUser(IdDto request, CancellationToken ct)
    {
        var isClosed = await _userRepository.CloseAsync(request.Id, ct);
        
        if (isClosed)
        {
            _logger.LogInformation($"user {request.Id} closed");
            return ApplicationResultDto<Guid>.Success(request.Id, ResultStatus.SuccessOk);
        }
        else
        {
            _logger.LogWarning($"problem with closing user {request.Id}");
            var error = ErrorResponseHelper.ToDictionary("user.close", "user id is invalid");
            return ApplicationResultDto<Guid>.Failure(ResultStatus.NotFound,error);
        }
    }
    
    public async Task<ApplicationResultDto<Guid>> OpenUser(IdDto request, CancellationToken ct)
    { 
        var isOpen = await _userRepository.OpenAsync(request.Id, ct);
        
        if (isOpen)
        {
            _logger.LogInformation($"user {request.Id} open");
            return ApplicationResultDto<Guid>.Success(request.Id, ResultStatus.SuccessOk);
        }
        else
        {
            _logger.LogWarning($"problem with opening user {request.Id}");
            var error = ErrorResponseHelper.ToDictionary("user.open", "user id is invalid");
            return ApplicationResultDto<Guid>.Failure(ResultStatus.NotFound,error);
        }
    }
    
    public async Task<ApplicationResultDto<Guid>> UpdateUserPassword(Guid userId, string password, CancellationToken ct)
    {
        if (String.IsNullOrWhiteSpace(password))
            return ApplicationResultDto<Guid>.Failure(ResultStatus.ValidationError,
                ErrorResponseHelper.ToDictionary("password", "password could not be empty"));

        var passwordHash = _passwordHasher.Generate(password);
        
        var result = await _userRepository.UpdatePasswordAsync(userId, passwordHash, ct);

        if (!result)
        {
            _logger.LogWarning($"for user {userId} password could not be changed , might it not exist");

            return ApplicationResultDto<Guid>.FailureNoContent(ResultStatus.ServerError);
        }

        _logger.LogInformation($"user {userId} password changed");
        
        return ApplicationResultDto<Guid>.Success(userId, ResultStatus.SuccessOk);
    }

    public async Task<ApplicationResultDto<Guid>> UpdateCurrentUserPassword(PasswordChangeDto dto,CancellationToken ct)
    {
        var user = await _userRepository.GetByIdAsync(dto.UserId, ct);
        
        if (user == null) 
            throw new UnauthorizedAccessException("Authenticated user was not found.");

        if (_passwordHasher.Verify(dto.OldPassword, user.PasswordHash))
            return await UpdateUserPassword(dto.UserId, dto.NewPassword, ct);
        else 
            return ApplicationResultDto<Guid>.Failure(ResultStatus.ValidationError, 
                ErrorResponseHelper.ToDictionary("password", "old password is invalid"));
    }
    
    public async Task<ApplicationResultDto<List<User>>> GetUsersWithFilters(UsersFiltersDto request, CancellationToken ct)
    {
        var validResult = ValidateFilters(request);
        if (validResult.Any)
            return ApplicationResultDto<List<User>>
                .Failure(ResultStatus.ValidationError, ErrorResponseHelper.ToDictionary(validResult.Items));
        
        var filters = UsersFiltersMapping.ToFilters(request);
        
        var users = await _userRepository.GetByFiltersAsync(filters, ct);
        
        _logger.LogInformation("Retrieved {UsersCount} users with filters.", users.Count);
        
        return users.Count == 0 ?
            ApplicationResultDto<List<User>>.SuccessNoContent() :
            ApplicationResultDto<List<User>>.Success(users,ResultStatus.SuccessOk);
    }

    public async Task<ApplicationResultDto<Guid>> UpdateUser( UserUpdateDto userUpdateDto, CancellationToken ct)
    {
        var userToUpdate = await _userRepository.GetByIdAsync(userUpdateDto.UserId , ct);

         _logger.LogInformation("try get user {UserId}",userUpdateDto.UserId);

         if (userToUpdate is null)
             return ApplicationResultDto<Guid>
             .Failure(ResultStatus.NotFound, 
                 ErrorResponseHelper.ToDictionary("UserUpdate.User.Null", "not fount user with this id."));
         
         var userToUpdateResult = UserFactory.BuildUpdated(userToUpdate, userUpdateDto);

         if (userToUpdateResult.IsFailure)
         {
             _logger.LogWarning("User update failed due to validation errors.");
             return ApplicationResultDto<Guid>
                 .Failure(ResultStatus.ValidationError, ErrorResponseHelper.ToDictionary(userToUpdateResult.Error));
         }

         await _userRepository.UpdateAsync(userToUpdateResult.Value, ct);
         
         _logger.LogInformation("user {userId} successful updated",userToUpdateResult.Value.Id);
         
        return ApplicationResultDto<Guid>.Success(userToUpdateResult.Value.Id, ResultStatus.SuccessOk);
    }
    
    private ErrorList ValidateFilters(UsersFiltersDto filtersDto)
    {
        var errors = new ErrorList();

        if (filtersDto is null)
        {
            errors.Add(new Error("UsersFilters.Null", "Filters dto is null."));
            return errors;
        }

        ValidateString(filtersDto.Name, "UsersFilters.Name.Invalid", "Name cannot be empty.", errors);
        ValidateString(filtersDto.Surname, "UsersFilters.Surname.Invalid", "Surname cannot be empty.", errors);
        ValidateString(filtersDto.PhoneNumber, "UsersFilters.Phone.Invalid", "Phone number cannot be empty.", errors);
        ValidateString(filtersDto.Country, "UsersFilters.Country.Invalid", "Country cannot be empty.", errors);
        ValidateString(filtersDto.City, "UsersFilters.City.Invalid", "City cannot be empty.", errors);
        ValidateString(filtersDto.Street, "UsersFilters.Street.Invalid", "Street cannot be empty.", errors);
        ValidateString(filtersDto.PostalCode, "UsersFilters.PostalCode.Invalid", "Postal code cannot be empty.", errors);
        ValidateString(filtersDto.Region, "UsersFilters.Region.Invalid", "Region cannot be empty.", errors);
        ValidateString(filtersDto.Apartment, "UsersFilters.Apartment.Invalid", "Apartment cannot be empty.", errors);

        if (filtersDto.UserRole.HasValue && !Enum.IsDefined(typeof(Role), filtersDto.UserRole.Value))
            errors.Add(new Error("UsersFilters.Role.Invalid", "Invalid user role."));

        return errors;
    }
    
    private static void ValidateString( string? value, string code, string message, ErrorList errors)
    {
        if (value is not null && string.IsNullOrWhiteSpace(value))
        {
            errors.Add(new Error(code, message));
        }
    }
}