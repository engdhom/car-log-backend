namespace CarLog.Application.Features.Client.Accounts.Common.SessionIssuer;

/// <summary>
/// A new access token and refresh token pair.
/// </summary>
/// <param name="RefreshTokenId">Id of the staged refresh token, used to link a rotated token.</param>
/// <param name="AccessToken">The bearer token for protected routes.</param>
/// <param name="AccessTokenExpiresAt">Access token expiry (UTC).</param>
/// <param name="RefreshToken">The token that renews the session.</param>
/// <param name="RefreshTokenExpiresAt">Refresh token expiry (UTC).</param>
internal sealed record IssuedSession(
    Guid RefreshTokenId,
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string RefreshToken,
    DateTime RefreshTokenExpiresAt);
