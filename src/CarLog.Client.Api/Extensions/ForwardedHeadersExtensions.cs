using System.Net;
using Microsoft.AspNetCore.HttpOverrides;

namespace CarLog.Client.Api.Extensions;

/// <summary>
/// Reads the real client address from X-Forwarded-For, only when it comes from a trusted proxy (Q-24).
/// </summary>
public static class ForwardedHeadersExtensions
{
    /// <summary>The configuration key of the trusted proxy addresses.</summary>
    private const string KnownProxiesKey = "ForwardedHeaders:KnownProxies";

    /// <summary>Trusts the loopback address and the proxies listed in configuration.</summary>
    public static IServiceCollection AddTrustedForwardedHeaders(this IServiceCollection services, IConfiguration configuration)
    {
        // Addresses of nginx or any other proxy in front of the API
        var knownProxies = configuration.GetSection(KnownProxiesKey).Get<string[]>() ?? [];

        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            foreach (var proxy in knownProxies)
            {
                options.KnownProxies.Add(IPAddress.Parse(proxy));
            }
        });

        return services;
    }
}
