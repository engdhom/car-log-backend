namespace CarLog.Application.Features.Client.Accounts.RequestPasswordReset.Dto;

/// <summary>
/// Input for step 1 of "Forgot your password?" (FR-7).
/// </summary>
/// <param name="Email">The account email.</param>
public sealed record RequestPasswordResetInDto(string Email);
