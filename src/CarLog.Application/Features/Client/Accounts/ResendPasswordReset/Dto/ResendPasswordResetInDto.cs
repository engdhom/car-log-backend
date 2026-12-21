namespace CarLog.Application.Features.Client.Accounts.ResendPasswordReset.Dto;

/// <summary>
/// Input for "Resend": Asks for a new password reset code from step 2 (FR-7).
/// </summary>
/// <param name="Email">The email the code goes to.</param>
public sealed record ResendPasswordResetInDto(string Email);
