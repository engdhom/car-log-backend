using CarLog.Application.Features.Client.Locations.GetCities;
using CarLog.Application.Features.Client.Locations.GetCities.Dto;
using CarLog.Application.Features.Client.Locations.GetCountries;
using CarLog.Application.Features.Client.Locations.GetCountries.Dto;
using CarLog.Application.Features.Client.Locations.GetRegions;
using CarLog.Application.Features.Client.Locations.GetRegions.Dto;

namespace CarLog.Client.Api.Endpoints;

/// <summary>
/// Routes of the country, region and city lists (FR-6) under /api/locations.
/// </summary>
internal static class LocationEndpoints
{
    /// <summary>Maps the anonymous location routes.</summary>
    public static IEndpointRouteBuilder MapLocationEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/locations");

        // Countries, Saudi Arabia first
        group.MapGet("/countries", async (IGetCountriesUseCase useCase, CancellationToken cancellationToken) =>
            Results.Ok(await useCase.ExecuteAsync(new GetCountriesInDto(), cancellationToken)));

        // Regions of a country
        group.MapGet("/countries/{countryId:guid}/regions", async (Guid countryId, IGetRegionsUseCase useCase, CancellationToken cancellationToken) =>
            Results.Ok(await useCase.ExecuteAsync(new GetRegionsInDto(countryId), cancellationToken)));

        // Cities of a region
        group.MapGet("/regions/{regionId:guid}/cities", async (Guid regionId, IGetCitiesUseCase useCase, CancellationToken cancellationToken) =>
            Results.Ok(await useCase.ExecuteAsync(new GetCitiesInDto(regionId), cancellationToken)));

        return routes;
    }
}
