using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.ResendPasswordReset.Dto;
using FluentValidation;

namespace CarLog.Application.Features.Client.Accounts.ResendPasswordReset;

/// <summary>
/// Validation rules for <see cref="ResendPasswordResetInDto"/>; expects normalised input.
/// </summary>
internal sealed class ResendPasswordResetValidator : AbstractValidator<ResendPasswordResetInDto>
{
    /// <summary>Creates the rules.</summary>
    public ResendPasswordResetValidator()
    {
        // A valid email
        RuleFor(input => input.Email).ValidEmail();
    }
}
