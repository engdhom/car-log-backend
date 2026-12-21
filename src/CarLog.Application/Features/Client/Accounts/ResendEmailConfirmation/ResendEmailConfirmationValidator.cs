using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.ResendEmailConfirmation.Dto;
using FluentValidation;

namespace CarLog.Application.Features.Client.Accounts.ResendEmailConfirmation;

/// <summary>
/// Validation rules for <see cref="ResendEmailConfirmationInDto"/>; expects normalised input.
/// </summary>
internal sealed class ResendEmailConfirmationValidator : AbstractValidator<ResendEmailConfirmationInDto>
{
    /// <summary>Creates the rules.</summary>
    public ResendEmailConfirmationValidator()
    {
        // A valid email
        RuleFor(input => input.Email).ValidEmail();
    }
}
