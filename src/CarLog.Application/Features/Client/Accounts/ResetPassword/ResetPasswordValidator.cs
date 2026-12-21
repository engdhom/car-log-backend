using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.ResetPassword.Dto;
using FluentValidation;

namespace CarLog.Application.Features.Client.Accounts.ResetPassword;

/// <summary>
/// Validation rules for <see cref="ResetPasswordInDto"/>; expects normalised input.
/// </summary>
internal sealed class ResetPasswordValidator : AbstractValidator<ResetPasswordInDto>
{
    /// <summary>Creates the rules.</summary>
    public ResetPasswordValidator()
    {
        // Email, code and the same password rules as registration (FR-7)
        RuleFor(input => input.Email).ValidEmail();
        RuleFor(input => input.Code).ValidCode();
        RuleFor(input => input.NewPassword).ValidNewPassword(input => input.Email);

        // The confirmation must match exactly (D-3)
        RuleFor(input => input.ConfirmNewPassword)
            .Equal(input => input.NewPassword).WithErrorCode(ValidationRuleCodes.PasswordsDoNotMatch);
    }
}
