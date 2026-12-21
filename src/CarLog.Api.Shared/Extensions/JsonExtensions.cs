using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.DependencyInjection;

namespace CarLog.Api.Shared.Extensions;

/// <summary>
/// JSON settings shared by the API hosts.
/// </summary>
public static class JsonExtensions
{
    /// <summary>Writes and reads enums by name (for example "Female"), never as numbers.</summary>
    public static IServiceCollection AddJsonDefaults(this IServiceCollection services)
    {
        // Enum names only; numeric values are refused
        services.Configure<JsonOptions>(options =>
            options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));

        return services;
    }
}
