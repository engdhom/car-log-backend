using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.RequestPasswordReset.Dto;
using FluentValidation;

namespace CarLog.Application.Features.Client.Accounts.RequestPasswordReset;

/// <summary>
/// Validation rules for <see cref="RequestPasswordResetInDto"/>; expects normalised input.
/// </summary>
internal sealed class RequestPasswordResetValidator : AbstractValidator<RequestPasswordResetInDto>
{
    /// <summary>Creates the rules.</summary>
    public RequestPasswordResetValidator()
    {
        // A valid email
        RuleFor(input => input.Email).ValidEmail();
    }
}
