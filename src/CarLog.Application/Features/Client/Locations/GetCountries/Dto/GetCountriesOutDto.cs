namespace CarLog.Application.Features.Client.Locations.GetCountries.Dto;

/// <summary>
/// One country in the list (FR-6).
/// </summary>
/// <param name="Id">The country id.</param>
/// <param name="NameAr">The Arabic name.</param>
/// <param name="NameEn">The English name.</param>
/// <param name="HasRegions">False hides the region and city fields.</param>
public sealed record GetCountriesOutDto(Guid Id, string NameAr, string NameEn, bool HasRegions);
