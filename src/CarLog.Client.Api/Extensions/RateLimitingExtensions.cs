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

    /// <summary>Error code returned when the IP limit is reached.</summary>
    private const string TooManyRequestsCode = "TooManyRequests";

    /// <summary>Registers a fixed window per IP address; 30 requests per minute unless configured.</summary>
    public static IServiceCollection AddAccountRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        // Limit and window from configuration, so test runs can raise or shorten them
        var limits = configuration.GetSection(RateLimitingOptions.SectionName).Get<RateLimitingOptions>() ?? new RateLimitingOptions();

        services.AddRateLimiter(options =>
        {
            // One counter per client IP address; behind a trusted proxy this is the forwarded address
            options.AddPolicy(AnonymousAccountPolicy, httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = limits.PermitLimit,
                        Window = limits.Window,
                        QueueLimit = 0
                    }));

            // Answer 429 in the same ProblemDetails shape as every other error
            options.OnRejected = async (context, cancellationToken) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;

                // Tell the client when the window ends, in whole seconds
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    context.HttpContext.Response.Headers.RetryAfter = ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString();
                }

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
