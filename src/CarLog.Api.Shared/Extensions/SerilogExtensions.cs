using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace CarLog.Api.Shared.Extensions;

/// <summary>
/// Sets up Serilog for an API host.
/// </summary>
public static class SerilogExtensions
{
    /// <summary>Replaces the default logging with Serilog, configured from the "Serilog" section.</summary>
    public static WebApplicationBuilder AddSerilogLogging(this WebApplicationBuilder builder)
    {
        // Read sinks and levels from configuration and enrich with request context
        builder.Services.AddSerilog((services, loggerConfiguration) => loggerConfiguration
            .ReadFrom.Configuration(builder.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext());

        return builder;
    }

    /// <summary>Logs one summary line per HTTP request.</summary>
    public static WebApplication UseRequestLogging(this WebApplication app)
    {
        // Serilog request logging middleware
        app.UseSerilogRequestLogging();

        return app;
    }
}
