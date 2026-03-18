using ECommercePlatform.Logic.Dtos;
using ECommercePlatform.Logic.Services.Users;
using Microsoft.AspNetCore.Mvc;
using ECommercePlatform.Api.Mappings;

namespace ECommercePlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] UserDto userRequest, CancellationToken ct)
    {
        var result = await _userService.CreateUser(userRequest, ct);

        return ApiResultMapper.ToActionResult(this,result);
    }
}
