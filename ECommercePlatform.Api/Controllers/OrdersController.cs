using ECommercePlatform.Api.Auth;
using ECommercePlatform.Api.Extensions;
using ECommercePlatform.Api.Mappings;
using ECommercePlatform.Core.Contracts.Providers.Payment;
using ECommercePlatform.Infrastructure.Abstractions.Payments;
using ECommercePlatform.Infrastructure.Services.Payments.Security.CallbackHmac;
using ECommercePlatform.Logic.Dtos;
using ECommercePlatform.Logic.Services.Orders;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ECommercePlatform.Api.Controllers;


[ApiController]
[Authorize]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly IPaymentCallbackHmacSecurityService _paymentCallbackHmacSecurityService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IOrderService orderService , ILogger<OrdersController> logger,
        IPaymentCallbackHmacSecurityService paymentCallbackHmacSecurityService)
    {
        _orderService = orderService;
        _logger = logger;
        _paymentCallbackHmacSecurityService = paymentCallbackHmacSecurityService;
    }
    
    [HttpPost("u/checkout")]
    [Authorize(Policy = AppPolicy.ActiveUserPolicy)]
    public async Task<IActionResult> Checkout([FromBody] CreateCheckoutRequestDto request ,CancellationToken ct)
    {
        var userId = HttpContext.GetUserId();

        var response  = await _orderService.CreateCheckout(request, userId, ct);
        
        return ApiResultMapper.ToActionResult(this,response);
    }
    
    [HttpPost("u/cancel-checkout")]
    [Authorize(Policy = AppPolicy.ActiveUserPolicy)]
    public async Task<IActionResult> CancelCheckout(CancellationToken ct)
    {
        var userId = HttpContext.GetUserId();

        var response  = await _orderService.CancelCheckout(userId,ct);
        
        return ApiResultMapper.ToActionResult(this,response);
    }
    
    [HttpPost("payment/fake-provider/callback")]
    [AllowAnonymous]
    public async Task<IActionResult> PaymentCallback
    ([FromBody] PaymentCallbackRequest request, CancellationToken ct)
    {
        _logger.LogInformation("Payment send callback");
        var metadata = new PaymentCallbackSignatureMetadata
        {
            Method = Request.Method,
            Path = Request.Path.Value ?? string.Empty,
            Timestamp = Request.Headers[PaymentCallbackHmacHeaderNames.Timestamp].FirstOrDefault(),
            ProvidedSignature = Request.Headers[PaymentCallbackHmacHeaderNames.Signature].FirstOrDefault()
        };
        
        if (!_paymentCallbackHmacSecurityService.IsValid(request, metadata))
        {
            _logger.LogWarning(
                "Invalid payment callback HMAC signature received.");

            return NoContent();
        }
        
        var result = await _orderService.FinalizeOrder(request, ct);

        return ApiResultMapper.ToActionResult(this, result);
    }
    
    [HttpGet("a/failed-finalization")]
    [Authorize(Policy = AppPolicy.AdminPolicy)]
    public async Task<IActionResult> GetFailedOrderFinalizations(CancellationToken ct)
    {
        var response = await _orderService.GetFailedOrderFinalizations(ct);

        return ApiResultMapper.ToActionResult(this, response);
    }

    [HttpGet("a/failed-finalization/{id:guid}")]
    [Authorize(Policy = AppPolicy.AdminPolicy)]
    public async Task<IActionResult> GetFailedOrderFinalization(
        [FromRoute] IdDto dto, CancellationToken ct)
    {
        var response = await _orderService.GetFailedOrderFinalization(dto, ct);

        return ApiResultMapper.ToActionResult(this, response);
    }

    [HttpDelete("a/failed-finalization/{id:guid}")]
    [Authorize(Policy = AppPolicy.AdminPolicy)]
    public async Task<IActionResult> DeleteFailedOrderFinalization(
        [FromRoute] IdDto dto, CancellationToken ct)
    {
        var response = await _orderService.DeleteFailedOrderFinalization(dto, ct);

        return ApiResultMapper.ToActionResult(this, response);
    }
    
    [HttpPost("a/{id:guid}/retry-delivery-confirmation")]
    [Authorize(Policy = AppPolicy.AdminPolicy)]
    public async Task<IActionResult> RetryDeliveryConfirmation(
        [FromRoute] IdDto dto, CancellationToken ct)
    {
        var response = await _orderService.RetryDeliveryConfirmation(dto, ct);

        return ApiResultMapper.ToActionResult(this, response);
    }
    
    [HttpGet("u/my")]
    [Authorize(Policy = AppPolicy.ActiveUserPolicy)]
    public async Task<IActionResult> GetMyOrders(CancellationToken ct)
    {
        var userId = HttpContext.GetUserId();

        var response = await _orderService.GetMyOrders(userId, ct);

        return ApiResultMapper.ToActionResult(this, response);
    }

    [HttpGet("u/{id:guid}")]
    [Authorize(Policy = AppPolicy.ActiveUserPolicy)]
    public async Task<IActionResult> GetMyOrder(
        [FromRoute] IdDto dto, CancellationToken ct)
    {
        var userId = HttpContext.GetUserId();

        var response = await _orderService.GetMyOrder(dto, userId, ct);

        return ApiResultMapper.ToActionResult(this, response);
    }

    [HttpPost("u/{id:guid}/confirm-completed")]
    [Authorize(Policy = AppPolicy.ActiveUserPolicy)]
    public async Task<IActionResult> ConfirmMyOrderCompleted(
        [FromRoute] IdDto dto, CancellationToken ct)
    {
        var userId = HttpContext.GetUserId();

        var response = await _orderService.ConfirmMyOrderCompleted(dto, userId, ct);

        return ApiResultMapper.ToActionResult(this, response);
    }
    
    [HttpGet("e/active")]
    [Authorize(Policy = AppPolicy.StaffPolicy)]
    public async Task<IActionResult> GetActiveOrdersForEmployee(CancellationToken ct)
    {
        var response = await _orderService.GetActiveOrdersForEmployee(ct);

        return ApiResultMapper.ToActionResult(this, response);
    }

    [HttpPost("e/{id:guid}/start-delivery")]
    [Authorize(Policy = AppPolicy.StaffPolicy)]
    public async Task<IActionResult> StartDelivery(
        [FromRoute] IdDto dto, CancellationToken ct)
    {
        var userId = HttpContext.GetUserId();
        
        var response = await _orderService.StartDelivery(userId,dto, ct);

        return ApiResultMapper.ToActionResult(this, response);
    }
    
    [HttpGet("a")]
    [Authorize(Policy = AppPolicy.AdminPolicy)]
    public async Task<IActionResult> GetAllOrdersForAdmin(
        [FromQuery] AdminOrdersQueryDto dto, CancellationToken ct)
    {
        var response = await _orderService.GetAllOrdersForAdmin(dto, ct);

        return ApiResultMapper.ToActionResult(this, response);
    }

    [HttpGet("a/{id:guid}")]
    [Authorize(Policy = AppPolicy.AdminPolicy)]
    public async Task<IActionResult> GetOrderForAdmin(
        [FromRoute] IdDto dto, CancellationToken ct)
    {
        var response = await _orderService.GetOrderForAdmin(dto, ct);

        return ApiResultMapper.ToActionResult(this, response);
    }

    [HttpPost("a/{id:guid}/cancel")]
    [Authorize(Policy = AppPolicy.AdminPolicy)]
    public async Task<IActionResult> CancelOrderByAdmin(
        [FromRoute] IdDto dto, CancellationToken ct)
    {
        var response = await _orderService.CancelOrderByAdmin(dto, ct);

        return ApiResultMapper.ToActionResult(this, response);
    }

    [HttpPost("a/complete-expired")]
    [Authorize(Policy = AppPolicy.AdminPolicy)]
    public async Task<IActionResult> CompleteExpiredInDeliveryOrders(CancellationToken ct)
    {
        var response = await _orderService.CompleteExpiredInDeliveryOrders(ct);

        return ApiResultMapper.ToActionResult(this, response);
    }
}