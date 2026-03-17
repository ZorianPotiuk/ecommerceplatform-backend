using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.ValueObjects;
using ECommercePlatform.Logic.Dtos;
using ECommercePlatform.Logic.Factories;

namespace ECommercePlatform.Logic.Services.Users;

public class UserService : IUserService
{
    private IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<string> CreateUser(UserDto userRequest, CancellationToken ct)
    {
        var userResult = UserFactory.Create(userRequest);

        if(userResult.IsFailure) 
            return string.Join('|',userResult.Error.Select(e => e.Message));

        try
        {
            await _userRepository.AddAsync(userResult.Value,ct);
        }
        catch (Exception ex)
        {
            return ex.ToString();
        }
        
        return "Success Operation";
    }
}
