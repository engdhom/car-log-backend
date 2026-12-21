using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.RefreshSession.Dto;
using FluentValidation;

namespace CarLog.Application.Features.Client.Accounts.RefreshSession;

/// <summary>
/// Validation rules for <see cref="RefreshSessionInDto"/>.
/// </summary>
internal sealed class RefreshSessionValidator : AbstractValidator<RefreshSessionInDto>
{
    /// <summary>Creates the rules.</summary>
    public RefreshSessionValidator()
    {
        // The token is required
        RuleFor(input => input.RefreshToken).NotEmpty().WithErrorCode(ValidationRuleCodes.RefreshTokenRequired);
    }
}
