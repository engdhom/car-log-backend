namespace CarLog.Application.Features.Client.Accounts.SignIn.Dto;

/// <summary>
/// A new session: the access token for protected routes and the refresh token that renews it (D-8).
/// </summary>
/// <param name="AccessToken">The bearer token, valid 60 minutes.</param>
/// <param name="AccessTokenExpiresAt">Access token expiry (UTC).</param>
/// <param name="RefreshToken">The refresh token, valid 30 days; null in the body when the website receives it in a cookie (A4).</param>
/// <param name="RefreshTokenExpiresAt">Refresh token expiry (UTC).</param>
public sealed record SignInOutDto(string AccessToken, DateTime AccessTokenExpiresAt, string? RefreshToken, DateTime RefreshTokenExpiresAt);
