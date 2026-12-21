namespace CarLog.Application.Features.Client.Accounts.Register.Dto;

/// <summary>
/// Input for creating an account (FR-1).
/// </summary>
/// <param name="FullName">The full name.</param>
/// <param name="Email">The sign-in email.</param>
/// <param name="Password">The new password.</param>
/// <param name="ConfirmPassword">The password typed again (D-3).</param>
/// <param name="HasAcceptedLegalDocuments">True when the Terms and the Privacy Policy were accepted (D-23).</param>
public sealed record RegisterInDto(
    string FullName,
    string Email,
    string Password,
    string ConfirmPassword,
    bool HasAcceptedLegalDocuments);
