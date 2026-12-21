using CarLog.Api.Shared.Identity;
using CarLog.Application.Abstractions.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace CarLog.Api.Shared.Extensions;

/// <summary>
/// Registers the current user of the request.
/// </summary>
public static class CurrentUserExtensions
{
    /// <summary>Adds <see cref="ICurrentUser"/> backed by the HTTP context.</summary>
    public static IServiceCollection AddCurrentUser(this IServiceCollection services)
    {
        // HTTP context access and the reader on top of it
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, HttpCurrentUser>();

        return services;
    }
}
