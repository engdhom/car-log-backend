using CarLog.Api.Shared.Extensions;
using CarLog.Client.Api.Endpoints;

namespace CarLog.Client.Api.Extensions;

/// <summary>
/// Maps all endpoint groups of the client (website and mobile) API.
/// </summary>
public static class EndpointExtensions
{
    /// <summary>Registers the health endpoint and every area's endpoints.</summary>
    public static WebApplication MapApiEndpoints(this WebApplication app)
    {
        // Health check
        app.MapHealthEndpoint();

        // One line per area
        app.MapAccountEndpoints();
        app.MapLocationEndpoints();
        app.MapLegalDocumentEndpoints();
        app.MapVehicleEndpoints();

        return app;
    }
}
