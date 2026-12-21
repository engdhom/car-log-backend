namespace CarLog.Application.Features.Client.Accounts.SignOut.Dto;

/// <summary>
/// Input for signing out of this browser (FR-4).
/// </summary>
/// <param name="RefreshToken">This browser's refresh token; holding it is the proof (Q-13).</param>
public sealed record SignOutInDto(string RefreshToken);
