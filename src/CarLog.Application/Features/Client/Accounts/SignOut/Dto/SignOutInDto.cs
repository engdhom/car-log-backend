namespace CarLog.Application.Features.Client.Accounts.SignOut.Dto;

/// <summary>
/// Input for signing out of this browser (FR-4).
/// </summary>
/// <param name="UserId">The signed-in user, from the access token.</param>
/// <param name="RefreshToken">This browser's refresh token.</param>
public sealed record SignOutInDto(Guid UserId, string RefreshToken);
