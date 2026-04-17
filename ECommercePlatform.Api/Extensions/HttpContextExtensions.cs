using System.Security.Claims;

namespace ECommercePlatform.Api.Extensions;

public static class HttpContextExtensions
{
    public static Guid GetUserId(this HttpContext httpContext)
    {
        var value = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(value, out var result))
            throw new UnauthorizedAccessException("Authenticated user does not contain a valid user id claim.");
        
        return result;
    }
}