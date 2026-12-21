namespace CarLog.Application.Features.Client.Accounts.RefreshSession.Dto;

/// <summary>
/// Input for renewing a session (D-8).
/// </summary>
/// <param name="RefreshToken">The current refresh token.</param>
public sealed record RefreshSessionInDto(string RefreshToken);
