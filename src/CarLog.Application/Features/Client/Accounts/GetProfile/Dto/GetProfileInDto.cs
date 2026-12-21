namespace CarLog.Application.Features.Client.Accounts.GetProfile.Dto;

/// <summary>
/// Input for reading the profile (FR-5).
/// </summary>
/// <param name="UserId">The signed-in user, from the access token.</param>
public sealed record GetProfileInDto(Guid UserId);
