using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CarLog.Client.Api.Extensions;

/// <summary>
/// Per-IP request limits for the anonymous account endpoints (D-7 leaves the IP limit to the backend).
/// </summary>
public static class RateLimitingExtensions
{
    /// <summary>Policy name used by the anonymous account routes.</summary>
    public const string AnonymousAccountPolicy = "anonymous-account";

    /// <summary>Requests allowed per IP address in one window.</summary>
    private const int PermitLimit = 30;

    /// <summary>Error code returned when the IP limit is reached.</summary>
    private const string TooManyRequestsCode = "TooManyRequests";

    /// <summary>Registers a fixed window of 30 requests per minute per IP address.</summary>
    public static IServiceCollection AddAccountRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            // One counter per client IP address
            options.AddPolicy(AnonymousAccountPolicy, httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = PermitLimit,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0
                    }));

            // Answer 429 in the same ProblemDetails shape as every other error
            options.OnRejected = async (context, cancellationToken) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;

                var problemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status429TooManyRequests,
                    Title = TooManyRequestsCode
                };
                problemDetails.Extensions["code"] = TooManyRequestsCode;

                var problemDetailsService = context.HttpContext.RequestServices.GetRequiredService<IProblemDetailsService>();
                await problemDetailsService.WriteAsync(new ProblemDetailsContext
                {
                    HttpContext = context.HttpContext,
                    ProblemDetails = problemDetails
                });
            };
        });

        return services;
    }
}
