using System.Text.RegularExpressions;
using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.UpdateProfile.Dto;
using FluentValidation;

namespace CarLog.Application.Features.Client.Accounts.UpdateProfile;

/// <summary>
/// Validation rules for <see cref="UpdateProfileInDto"/>; expects normalised input.
/// Location consistency needs the database, so the use case checks it.
/// </summary>
internal sealed partial class UpdateProfileValidator : AbstractValidator<UpdateProfileInDto>
{
    /// <summary>The Saudi country code.</summary>
    private const string SaudiCountryCode = "+966";

    /// <summary>Creates the rules.</summary>
    public UpdateProfileValidator()
    {
        // The same name rules as registration
        RuleFor(input => input.FullName).ValidFullName();

        // A Saudi number is +9665 and 8 digits; any other is E.164 (D-13)
        RuleFor(input => input.PhoneNumber)
            .Must(phoneNumber => phoneNumber!.StartsWith(SaudiCountryCode, StringComparison.Ordinal)
                ? SaudiMobile().IsMatch(phoneNumber)
                : InternationalNumber().IsMatch(phoneNumber))
            .WithErrorCode(ValidationRuleCodes.PhoneNumberInvalid)
            .When(input => input.PhoneNumber is not null);

        // Only the defined genders
        RuleFor(input => input.Gender)
            .IsInEnum().WithErrorCode(ValidationRuleCodes.GenderInvalid);
    }

    /// <summary>+9665 followed by 8 digits.</summary>
    [GeneratedRegex(@"^\+9665[0-9]{8}$")]
    private static partial Regex SaudiMobile();

    /// <summary>E.164: a plus, a non-zero digit, then 7 to 14 digits.</summary>
    [GeneratedRegex(@"^\+[1-9][0-9]{7,14}$")]
    private static partial Regex InternationalNumber();
}
