namespace CarLog.Application.Features.Client.Accounts.RequestPasswordReset.Dto;

/// <summary>
/// Result of step 1; always the same, whether the email is registered or not (D-18). HTTP 202.
/// </summary>
public sealed record RequestPasswordResetOutDto;
