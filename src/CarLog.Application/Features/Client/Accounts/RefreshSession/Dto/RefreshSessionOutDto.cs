namespace CarLog.Application.Features.Client.Accounts.RefreshSession.Dto;

/// <summary>
/// The renewed session; the previous refresh token no longer works.
/// </summary>
/// <param name="AccessToken">The bearer token, valid 60 minutes.</param>
/// <param name="AccessTokenExpiresAt">Access token expiry (UTC).</param>
/// <param name="RefreshToken">The new refresh token, valid 30 days; null in the body when the website receives it in a cookie (A4).</param>
/// <param name="RefreshTokenExpiresAt">Refresh token expiry (UTC).</param>
public sealed record RefreshSessionOutDto(string AccessToken, DateTime AccessTokenExpiresAt, string? RefreshToken, DateTime RefreshTokenExpiresAt);
