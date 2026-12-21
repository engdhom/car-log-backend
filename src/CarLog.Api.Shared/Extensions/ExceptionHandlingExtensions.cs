using CarLog.Api.Shared.ExceptionHandling;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace CarLog.Api.Shared.Extensions;

/// <summary>
/// Sets up the global exception handler for an API host.
/// </summary>
public static class ExceptionHandlingExtensions
{
    /// <summary>Registers ProblemDetails and the global exception handler.</summary>
    public static IServiceCollection AddGlobalExceptionHandling(this IServiceCollection services)
    {
        // ProblemDetails writer and the handler that uses it
        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionHandler>();

        // Unreadable bodies throw in every environment, so they get the same ProblemDetails shape
        services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = true);

        return services;
    }

    /// <summary>Adds the exception handling middleware to the pipeline.</summary>
    public static WebApplication UseGlobalExceptionHandling(this WebApplication app)
    {
        // Route unhandled exceptions to the registered handler
        app.UseExceptionHandler();

        return app;
    }
}
