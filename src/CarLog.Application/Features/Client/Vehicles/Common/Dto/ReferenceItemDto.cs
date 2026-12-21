namespace CarLog.Application.Features.Client.Vehicles.Common.Dto;

/// <summary>
/// A make or model from the reference list.
/// </summary>
/// <param name="Id">The id.</param>
/// <param name="NameAr">The Arabic name.</param>
/// <param name="NameEn">The English name.</param>
public sealed record ReferenceItemDto(Guid Id, string NameAr, string NameEn);
