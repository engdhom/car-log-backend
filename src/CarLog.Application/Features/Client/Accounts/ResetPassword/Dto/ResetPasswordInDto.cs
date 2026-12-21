namespace CarLog.Application.Features.Client.Accounts.ResetPassword.Dto;

/// <summary>
/// Input for step 2 of "Forgot your password?" (FR-7).
/// </summary>
/// <param name="Email">The account email.</param>
/// <param name="Code">The 8-digit reset code.</param>
/// <param name="NewPassword">The new password.</param>
/// <param name="ConfirmNewPassword">The new password typed again (D-3).</param>
public sealed record ResetPasswordInDto(string Email, string Code, string NewPassword, string ConfirmNewPassword);
