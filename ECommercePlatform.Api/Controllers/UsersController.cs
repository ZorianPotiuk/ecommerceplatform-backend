using ECommercePlatform.Logic.Dtos;
using ECommercePlatform.Logic.Services.Users;
using Microsoft.AspNetCore.Mvc;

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
    public async Task<ActionResult<string>> CreateUser([FromBody] UserDto userRequest, CancellationToken ct)
    {
        var result = await _userService.CreateUser(userRequest, ct);

        return result;
    }
}
