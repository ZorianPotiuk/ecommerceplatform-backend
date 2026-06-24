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
}