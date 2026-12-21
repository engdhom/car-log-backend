namespace CarLog.Application.Features.Client.Accounts.Common.ProfileReader;

/// <summary>
/// A chosen country, region or city in the profile.
/// </summary>
/// <param name="Id">The location id.</param>
/// <param name="NameAr">The Arabic name.</param>
/// <param name="NameEn">The English name.</param>
public sealed record LocationOutDto(Guid Id, string NameAr, string NameEn);
