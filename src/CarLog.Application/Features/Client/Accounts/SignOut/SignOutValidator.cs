using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.SignOut.Dto;
using FluentValidation;

namespace CarLog.Application.Features.Client.Accounts.SignOut;

/// <summary>
/// Validation rules for <see cref="SignOutInDto"/>.
/// </summary>
internal sealed class SignOutValidator : AbstractValidator<SignOutInDto>
{
    /// <summary>Creates the rules.</summary>
    public SignOutValidator()
    {
        // The token of this browser is required
        RuleFor(input => input.RefreshToken).NotEmpty().WithErrorCode(ValidationRuleCodes.RefreshTokenRequired);
    }
}
