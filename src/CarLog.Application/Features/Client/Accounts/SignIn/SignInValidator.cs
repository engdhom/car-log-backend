using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.SignIn.Dto;
using FluentValidation;

namespace CarLog.Application.Features.Client.Accounts.SignIn;

/// <summary>
/// Validation rules for <see cref="SignInInDto"/>; registration password rules do not apply (D-42).
/// </summary>
internal sealed class SignInValidator : AbstractValidator<SignInInDto>
{
    /// <summary>Creates the rules.</summary>
    public SignInValidator()
    {
        // A valid email and a non-empty password
        RuleFor(input => input.Email).ValidEmail();
        RuleFor(input => input.Password).NotEmpty().WithErrorCode(ValidationRuleCodes.PasswordRequired);
    }
}
