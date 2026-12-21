using System.Text;
using CarLog.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace CarLog.Client.Api.Extensions;

/// <summary>
/// Sets up JWT bearer authentication for the client API.
/// </summary>
public static class AuthenticationExtensions
{
    /// <summary>Error code returned when the access token is missing, invalid or expired.</summary>
    private const string SessionExpiredCode = "SessionExpired";

    /// <summary>Validates access tokens issued by the Infrastructure issuer, with the same "Jwt" settings.</summary>
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var settings = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();

        // Bearer tokens signed with HS256; expiry is exact (no clock skew)
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = settings.Issuer,
                    ValidAudience = settings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SigningKey)),
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    ClockSkew = TimeSpan.Zero
                };

                // Answer 401 in the same ProblemDetails shape as every other error
                options.Events = new JwtBearerEvents
                {
                    OnChallenge = async context =>
                    {
                        context.HandleResponse();
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;

                        var problemDetails = new ProblemDetails
                        {
                            Status = StatusCodes.Status401Unauthorized,
                            Title = SessionExpiredCode
                        };
                        problemDetails.Extensions["code"] = SessionExpiredCode;

                        var problemDetailsService = context.HttpContext.RequestServices.GetRequiredService<IProblemDetailsService>();
                        await problemDetailsService.WriteAsync(new ProblemDetailsContext
                        {
                            HttpContext = context.HttpContext,
                            ProblemDetails = problemDetails
                        });
                    }
                };
            });

        services.AddAuthorization();

        return services;
    }
}
