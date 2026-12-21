namespace CarLog.Application.Features.Client.Locations.GetCities.Dto;

/// <summary>
/// Input for listing the cities of a region by Arabic name.
/// </summary>
/// <param name="RegionId">The region id.</param>
public sealed record GetCitiesInDto(Guid RegionId);
