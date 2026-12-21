using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.Register.Dto;
using FluentValidation;

namespace CarLog.Application.Features.Client.Accounts.Register;

/// <summary>
/// Validation rules for <see cref="RegisterInDto"/> (FR-1); expects normalised input.
/// </summary>
internal sealed class RegisterValidator : AbstractValidator<RegisterInDto>
{
    /// <summary>Creates the rules.</summary>
    public RegisterValidator()
    {
        // Name, email and password rules shared with the other account features
        RuleFor(input => input.FullName).ValidFullName();
        RuleFor(input => input.Email).ValidEmail();
        RuleFor(input => input.Password).ValidNewPassword(input => input.Email);

        // The confirmation must match exactly (D-3)
        RuleFor(input => input.ConfirmPassword)
            .Equal(input => input.Password).WithErrorCode(ValidationRuleCodes.PasswordsDoNotMatch);

        // Consent is required (D-23)
        RuleFor(input => input.HasAcceptedLegalDocuments)
            .Equal(true).WithErrorCode(ValidationRuleCodes.LegalDocumentsNotAccepted);
    }
}
