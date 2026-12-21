namespace CarLog.Application.Features.Client.Locations.GetCities.Dto;

/// <summary>
/// One city in the list (FR-6).
/// </summary>
/// <param name="Id">The city id.</param>
/// <param name="NameAr">The Arabic name.</param>
/// <param name="NameEn">The English name.</param>
public sealed record GetCitiesOutDto(Guid Id, string NameAr, string NameEn);
