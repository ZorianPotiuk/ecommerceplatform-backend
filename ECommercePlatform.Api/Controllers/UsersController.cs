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
    
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var result = await _userService.GetUsers(ct);

        return ApiResultMapper.ToActionResult(this,result);
    }
    
    [HttpPost("filtered")]
    public async Task<IActionResult> GetWithFilters([FromBody] UsersFiltersDto request,CancellationToken ct)
    {
        var result = await _userService.GetUsersWithFilters(request, ct);
        
        return ApiResultMapper.ToActionResult(this,result);   
    } 
    
    [HttpPost("close")]
    public async Task<IActionResult> Close([FromBody] UserIdDto request,CancellationToken ct)
    {
        var result = await _userService.CloserUser(request, ct);
        
        return ApiResultMapper.ToActionResult(this,result);   
    } 
    
    [HttpPost("open")]
    public async Task<IActionResult> Open([FromBody] UserIdDto request,CancellationToken ct)
    {
        var result = await _userService.OpenUser(request, ct);
        
        return ApiResultMapper.ToActionResult(this,result);   
    } 
    
    [HttpPost("signin")]
    public async Task<IActionResult> SignIn([FromBody] LoginDto request,CancellationToken ct)
    {
        var result = await _userService.SignIn(request,ct);
        
        return ApiResultMapper.ToActionResult(this,result);   
    } 
    
    [HttpPost("signup")]
    public async Task<IActionResult> SignUp([FromBody] SignUpDto signUpDto, CancellationToken ct)
    {
        var result = await _userService.SignUp(signUpDto, ct);

        return ApiResultMapper.ToActionResult(this,result);
    }
    
    [HttpPatch]
    public async Task<IActionResult> Update([FromBody] UserUpdateDto request, CancellationToken ct)
    {
        var result = await _userService.UpdateUser(request,ct);

        return ApiResultMapper.ToActionResult(this,result);
    }
}
