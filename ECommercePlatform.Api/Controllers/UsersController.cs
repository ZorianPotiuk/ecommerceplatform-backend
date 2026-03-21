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
    public async Task<IActionResult> CreateUser([FromBody] UserCreateDto userCreateRequest, CancellationToken ct)
    {
        var result = await _userService.Create(userCreateRequest, ct);

        return ApiResultMapper.ToActionResult(this,result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto request,CancellationToken ct)
    {
        var result = await _userService.Login(request,ct);
        
        return ApiResultMapper.ToActionResult(this,result);   
    } 
    [HttpPost("signup")]
    public async Task<IActionResult> SignUp([FromBody] SignUpDto signUpDto, CancellationToken ct)
    {
        var result = await _userService.SignUp(signUpDto, ct);

        return ApiResultMapper.ToActionResult(this,result);
    }
}
