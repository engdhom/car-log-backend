using CarLog.Api.Shared.ExceptionHandling;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace CarLog.Api.Shared.Extensions;

/// <summary>
/// Sets up the global exception handler for an API host.
/// </summary>
public static class ExceptionHandlingExtensions
{
    /// <summary>Error code of a body sent without a JSON Content-Type.</summary>
    private const string UnsupportedMediaTypeCode = "UnsupportedMediaType";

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

        // A body without a JSON Content-Type is refused before the handler runs, with an empty 415;
        // give it the same ProblemDetails shape (Team Leader decision)
        app.UseStatusCodePages(async statusCodeContext =>
        {
            var httpContext = statusCodeContext.HttpContext;
            if (httpContext.Response.StatusCode != StatusCodes.Status415UnsupportedMediaType)
            {
                return;
            }

            var problemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status415UnsupportedMediaType,
                Title = "The request body must be sent as application/json."
            };
            problemDetails.Extensions["code"] = UnsupportedMediaTypeCode;

            var problemDetailsService = httpContext.RequestServices.GetRequiredService<IProblemDetailsService>();
            await problemDetailsService.WriteAsync(new ProblemDetailsContext { HttpContext = httpContext, ProblemDetails = problemDetails });
        });

        return app;
    }
}
