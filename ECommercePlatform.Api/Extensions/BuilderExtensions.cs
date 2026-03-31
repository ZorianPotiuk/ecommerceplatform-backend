using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.Api.Extensions;

public static class BuilderExtensions
{
    public static IMvcBuilder AddCustomInvalidModelStateResponse(this IMvcBuilder builder)
    {
        builder.ConfigureApiBehaviorOptions(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var logger = context.HttpContext.RequestServices
                    .GetRequiredService<ILogger<Program>>();

                logger.LogWarning(
                    "Invalid request data for path {Path}",
                    context.HttpContext.Request.Path);

                return new BadRequestObjectResult(new
                {
                    message = "Invalid request data."
                });
            };
        });

        return builder;
    }   
    
    
}