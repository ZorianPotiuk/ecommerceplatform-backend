using System.Text;
using ECommercePlatform.Api.Auth;
using ECommercePlatform.Infrastructure.Services.Jwt;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ECommercePlatform.Api.Extensions;

public static class ApiExtensions
{
    public static void AddApiAuthentication(this IServiceCollection service, IConfiguration configuration)
    {
        var jwtOptions = configuration.GetSection("JwtOptions").Get<JwtOptions>()
                         ?? throw new InvalidOperationException("JwtOptions are not configured.");
        
        service.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
                {
                    options.TokenValidationParameters = new()
                    {
                        ValidateIssuer = false,
                        ValidateAudience = false,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(jwtOptions.SecretKey))
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = context =>
                        {
                            var cookieToken = context.Request.Cookies["Nice-cookies"];

                            if (!string.IsNullOrWhiteSpace(cookieToken))
                                context.Token = cookieToken;
                            
                            return Task.CompletedTask;
                        }
                    };
                }
            );

        service.AddAuthorization(
            options =>
            {
                options.AddPolicy(AppPolicy.AdminPolicy, policy =>
                    policy.RequireRole(AppRoles.Administrator));

                options.AddPolicy(AppPolicy.StaffPolicy, policy =>
                    policy.RequireRole(AppRoles.Administrator, AppRoles.Employee));

                options.AddPolicy(AppPolicy.ActiveUserPolicy, policy =>
                    policy.RequireRole(
                        AppRoles.Customer,
                        AppRoles.Employee,
                        AppRoles.Administrator));
            });
    }
}