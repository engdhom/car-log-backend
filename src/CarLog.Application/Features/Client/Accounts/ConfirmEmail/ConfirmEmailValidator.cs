using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.ConfirmEmail.Dto;
using FluentValidation;

namespace CarLog.Application.Features.Client.Accounts.ConfirmEmail;

/// <summary>
/// Validation rules for <see cref="ConfirmEmailInDto"/>; expects normalised input.
/// </summary>
internal sealed class ConfirmEmailValidator : AbstractValidator<ConfirmEmailInDto>
{
    /// <summary>Creates the rules.</summary>
    public ConfirmEmailValidator()
    {
        // A valid email and an 8-digit code
        RuleFor(input => input.Email).ValidEmail();
        RuleFor(input => input.Code).ValidCode();
    }
}
