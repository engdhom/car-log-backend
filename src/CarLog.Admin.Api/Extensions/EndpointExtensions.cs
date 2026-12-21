using CarLog.Api.Shared.Extensions;

namespace CarLog.Admin.Api.Extensions;

/// <summary>
/// Maps all endpoint groups of the admin panel API.
/// </summary>
public static class EndpointExtensions
{
    /// <summary>Registers the health endpoint and every area's endpoints.</summary>
    public static WebApplication MapApiEndpoints(this WebApplication app)
    {
        // Health check
        app.MapHealthEndpoint();

        // One line per area

        return app;
    }
}
