using ECommercePlatform.Api.Auth;
using ECommercePlatform.Api.Extensions;
using ECommercePlatform.Api.Mappings;
using ECommercePlatform.Logic.Dtos;
using ECommercePlatform.Logic.Services.Orders;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ECommercePlatform.Api.Controllers;


[ApiController]
[Authorize]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private IOrderService _orderService;
    
    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }
    
    [HttpPost("checkout")]
    [Authorize(Policy = AppPolicy.ActiveUserPolicy)]
    public async Task<IActionResult> Checkout([FromBody] CreateCheckoutRequestDto request ,CancellationToken ct)
    {
        var userId = HttpContext.GetUserId();

        var response  = await _orderService.CreateCheckout(request, userId, ct);
        
        return ApiResultMapper.ToActionResult(this,response);
    }
    
    [HttpPost("cancel_checkout")]
    [Authorize(Policy = AppPolicy.ActiveUserPolicy)]
    public async Task<IActionResult> CancelCheckout(CancellationToken ct)
    {
        var userId = HttpContext.GetUserId();

        var response  = await _orderService.CancelCheckout(userId,ct);
        
        return ApiResultMapper.ToActionResult(this,response);
    }
}