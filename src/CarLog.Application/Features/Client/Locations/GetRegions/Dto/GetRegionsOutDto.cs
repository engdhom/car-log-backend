namespace CarLog.Application.Features.Client.Locations.GetRegions.Dto;

/// <summary>
/// One region in the list (FR-6).
/// </summary>
/// <param name="Id">The region id.</param>
/// <param name="NameAr">The Arabic name.</param>
/// <param name="NameEn">The English name.</param>
public sealed record GetRegionsOutDto(Guid Id, string NameAr, string NameEn);
