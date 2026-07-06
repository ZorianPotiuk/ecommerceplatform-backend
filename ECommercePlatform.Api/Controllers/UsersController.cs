using ECommercePlatform.Api.Auth;
using ECommercePlatform.Api.Extensions;
using ECommercePlatform.Logic.Dtos;
using ECommercePlatform.Logic.Services.Users;
using Microsoft.AspNetCore.Mvc;
using ECommercePlatform.Api.Mappings;
using ECommercePlatform.Api.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace ECommercePlatform.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly AuthCookieOptions _authCookieOptions;

    public UsersController(IUserService userService, IOptions<AuthCookieOptions> authCookieOptions)
    {
        _userService = userService;
        _authCookieOptions = authCookieOptions.Value;
    }

    [HttpPost("a")]
    [Authorize(Policy = AppPolicy.AdminPolicy)]
    public async Task<IActionResult> CreateUser([FromBody] UserCreateDto userCreateRequest, CancellationToken ct)
    {
        var result = await _userService.Create(userCreateRequest, ct);

        return ApiResultMapper.ToActionResult(this,result);
    }
    
    [HttpGet("a")]
    [Authorize(Policy = AppPolicy.AdminPolicy)]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var result = await _userService.GetUsers(ct);

        return ApiResultMapper.ToActionResult(this,result);
    }
    
    [HttpGet("u/me")]
    [Authorize(Policy = AppPolicy.ActiveUserPolicy)]
    public async Task<IActionResult> GetMe(CancellationToken ct)
    {
        var userId = HttpContext.GetUserId();
        
        var result = await _userService.GetMyProfile(userId, ct);

        return ApiResultMapper.ToActionResult(this,result);
    }
    
    [HttpPost("a/filtered")]
    [Authorize(Policy = AppPolicy.AdminPolicy)]
    public async Task<IActionResult> GetWithFilters([FromBody] UsersFiltersDto request,CancellationToken ct)
    {
        var result = await _userService.GetUsersWithFilters(request, ct);
        
        return ApiResultMapper.ToActionResult(this,result);   
    } 
    
    [HttpPost("a/close")]
    [Authorize(Policy = AppPolicy.AdminPolicy)]
    public async Task<IActionResult> Close([FromBody] IdDto request,CancellationToken ct)
    {
        var result = await _userService.UpdateUserStatus(request,false, ct);
        
        return ApiResultMapper.ToActionResult(this,result);   
    } 
    
    [HttpPost("a/open")]
    [Authorize(Policy = AppPolicy.AdminPolicy)]
    public async Task<IActionResult> Open([FromBody] IdDto request,CancellationToken ct)
    {
        var result = await _userService.UpdateUserStatus(request,true, ct);
        
        return ApiResultMapper.ToActionResult(this,result);   
    } 
    
    [HttpPost("signin")]
    [AllowAnonymous]
    public async Task<IActionResult> SignIn([FromBody] LoginDto request,CancellationToken ct)
    {
        var result = await _userService.SignIn(request,ct);
        
        if (result.IsSuccess)
        {
            Response.Cookies.Append(
                "Nice-cookies",
                result.Value!,
                CreateAuthCookieOptions(includeExpiration: true));
        }

        var response = result.IsSuccess 
            ? ApplicationResultDto<string>.SuccessNoContent()
            : result;
        
        return ApiResultMapper.ToActionResult(this,response);   
    } 
    
    [HttpPost("signup")]
    [AllowAnonymous]
    public async Task<IActionResult> SignUp([FromBody] SignUpDto signUpDto, CancellationToken ct)
    {
        var result = await _userService.SignUp(signUpDto, ct);

        return ApiResultMapper.ToActionResult(this,result);
    }
    
    [HttpPatch("a")]
    [Authorize(Policy = AppPolicy.AdminPolicy)]
    public async Task<IActionResult> Update([FromBody] UserUpdateDto request, CancellationToken ct)
    {
        var result = await _userService.UpdateUser(request,ct);

        return ApiResultMapper.ToActionResult(this,result);
    }
    
    [HttpPatch("u/profile")]
    [Authorize(Policy = AppPolicy.ActiveUserPolicy)]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateMyProfileRequest request, CancellationToken ct)
    {
        var userId = HttpContext.GetUserId();
        
        var dto = UserRequestMapper.ToDto(userId, request);
        
        var result = await _userService.UpdateUser(dto,ct);

        return ApiResultMapper.ToActionResult(this,result);
    }
    
    [HttpPatch("a/password")]
    [Authorize(Policy = AppPolicy.AdminPolicy)]
    public async Task<IActionResult> UpdatePassword([FromBody] AdminPasswordChangeRequest request, CancellationToken ct)
    {
        var adminId = HttpContext.GetUserId();
        
        var result = await _userService.UpdateUserPassword(adminId, request.UserId,request.Password, ct);

        return ApiResultMapper.ToActionResult(this,result);
    }
    
    [HttpPatch("u/password")]
    [Authorize(Policy = AppPolicy.ActiveUserPolicy)]
    public async Task<IActionResult> UpdateCurrentUserPassword([FromBody] PasswordChangeRequest request, CancellationToken ct)
    {
        var userId = HttpContext.GetUserId();
        
        var dto = UserRequestMapper.ToDto(userId, request);
        
        var result = await _userService.UpdateCurrentUserPassword(dto,ct);

        return ApiResultMapper.ToActionResult(this,result);
    }
    
    [HttpPost("logout")]
    [Authorize]
    public IActionResult Logout()
    {
        Response.Cookies.Delete(
            "Nice-cookies",
            CreateAuthCookieOptions(includeExpiration: false));
        
        return NoContent();
    }
    
    private CookieOptions CreateAuthCookieOptions(bool includeExpiration)
    {
        var options = new CookieOptions
        {
            HttpOnly = true,
            Secure = _authCookieOptions.Secure,
            SameSite = _authCookieOptions.SameSite,
            Path = "/"
        };

        if (includeExpiration)
            options.Expires = DateTimeOffset.UtcNow.AddHours(_authCookieOptions.ExpireHours);

        return options;
    }
}
