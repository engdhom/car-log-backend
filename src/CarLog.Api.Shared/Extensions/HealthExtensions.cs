using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace CarLog.Api.Shared.Extensions;

/// <summary>
/// Sets up the health endpoint for an API host.
/// </summary>
public static class HealthExtensions
{
    /// <summary>Registers the health check services.</summary>
    public static IServiceCollection AddHealthEndpoint(this IServiceCollection services)
    {
        // Built-in health checks, no individual checks yet
        services.AddHealthChecks();

        return services;
    }

    /// <summary>Maps GET /health.</summary>
    public static IEndpointRouteBuilder MapHealthEndpoint(this IEndpointRouteBuilder app)
    {
        // Returns "Healthy" with 200 while the host is up
        app.MapHealthChecks("/health");

        return app;
    }
}
