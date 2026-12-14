using System.Net;
using Microsoft.AspNetCore.HttpOverrides;

namespace ECommercePlatform.Api.Middleware;

public static class ReverseProxyMiddleware
{
    public static void AddReverseProxy(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedProto;

            var proxyIp = configuration["ReverseProxy:KnownProxy"];

            if (!string.IsNullOrWhiteSpace(proxyIp))
                options.KnownProxies.Add(IPAddress.Parse(proxyIp));
        });
    }
}

