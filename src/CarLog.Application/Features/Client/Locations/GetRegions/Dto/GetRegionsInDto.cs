namespace CarLog.Application.Features.Client.Locations.GetRegions.Dto;

/// <summary>
/// Input for listing the regions of a country by Arabic name.
/// </summary>
/// <param name="CountryId">The country id.</param>
public sealed record GetRegionsInDto(Guid CountryId);
