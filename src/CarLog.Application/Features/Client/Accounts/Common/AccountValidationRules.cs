using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using FluentValidation;

namespace CarLog.Application.Features.Client.Accounts.Common;

/// <summary>
/// Field rules shared by the account validators. Each field reports only its first failing rule.
/// Values are expected to be normalised by <see cref="InputNormalizer"/> first.
/// </summary>
internal static partial class AccountValidationRules
{
    /// <summary>Full name: required, 2 to 100 characters, Arabic or English letters, space, hyphen, apostrophe (FR-1, D-28).</summary>
    public static IRuleBuilderOptions<T, string> ValidFullName<T>(this IRuleBuilderInitial<T, string> rule) =>
        rule.Cascade(CascadeMode.Stop)
            .NotEmpty().WithErrorCode(ValidationRuleCodes.FullNameRequired)
            .Length(2, 100).WithErrorCode(ValidationRuleCodes.FullNameLength)
            .Matches(FullNameCharacters()).WithErrorCode(ValidationRuleCodes.FullNameLetters);

    /// <summary>Email: required, a part before @ and a domain with a dot, at most 256 characters (FR-1).</summary>
    public static IRuleBuilderOptions<T, string> ValidEmail<T>(this IRuleBuilderInitial<T, string> rule) =>
        rule.Cascade(CascadeMode.Stop)
            .NotEmpty().WithErrorCode(ValidationRuleCodes.EmailRequired)
            .MaximumLength(256).WithErrorCode(ValidationRuleCodes.EmailFormat)
            .Matches(EmailShape()).WithErrorCode(ValidationRuleCodes.EmailFormat);

    /// <summary>New password: the five rules of FR-1 "Password Rules", in the D-43 order.</summary>
    public static IRuleBuilderOptions<T, string> ValidNewPassword<T>(this IRuleBuilderInitial<T, string> rule, Func<T, string> email) =>
        rule.Cascade(CascadeMode.Stop)
            .NotEmpty().WithErrorCode(ValidationRuleCodes.PasswordRequired)
            .Must(HasAllowedLength).WithErrorCode(ValidationRuleCodes.PasswordLength)
            .Must(HasNoForbiddenCharacter).WithErrorCode(ValidationRuleCodes.PasswordForbiddenCharacter)
            .Must(HasLetterAndDigit).WithErrorCode(ValidationRuleCodes.PasswordLetterAndDigit)
            .Must((input, password) => !string.Equals(password, email(input), StringComparison.OrdinalIgnoreCase))
            .WithErrorCode(ValidationRuleCodes.PasswordEqualsEmail);

    /// <summary>One-time code: required and exactly 8 digits (FR-2).</summary>
    public static IRuleBuilderOptions<T, string> ValidCode<T>(this IRuleBuilderInitial<T, string> rule) =>
        rule.Cascade(CascadeMode.Stop)
            .NotEmpty().WithErrorCode(ValidationRuleCodes.CodeRequired)
            .Matches(EightDigits()).WithErrorCode(ValidationRuleCodes.CodeFormat);

    /// <summary>Length of 8 to 128 Unicode code points, counted after NFC (D-37).</summary>
    private static bool HasAllowedLength(string password)
    {
        var codePoints = password.EnumerateRunes().Count();

        return codePoints is >= AccountRules.MinPasswordLength and <= AccountRules.MaxPasswordLength;
    }

    /// <summary>No character from Cc, Cf, Cs, Co, Zl or Zp (D-44).</summary>
    private static bool HasNoForbiddenCharacter(string password)
    {
        // A lone surrogate half reports Surrogate (Cs); a valid pair reports the category of its character
        for (var index = 0; index < password.Length; index++)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(password, index);
            if (category is UnicodeCategory.Control
                or UnicodeCategory.Format
                or UnicodeCategory.Surrogate
                or UnicodeCategory.PrivateUse
                or UnicodeCategory.LineSeparator
                or UnicodeCategory.ParagraphSeparator)
            {
                return false;
            }

            // Skip the low half of a valid surrogate pair
            if (char.IsHighSurrogate(password[index]) && index + 1 < password.Length && char.IsLowSurrogate(password[index + 1]))
            {
                index++;
            }
        }

        return true;
    }

    /// <summary>At least one letter from Lu, Ll, Lt or Lo and one decimal digit from Nd (D-37, D-38).</summary>
    private static bool HasLetterAndDigit(string password)
    {
        var hasLetter = false;
        var hasDigit = false;
        foreach (var rune in password.EnumerateRunes())
        {
            var category = Rune.GetUnicodeCategory(rune);
            hasLetter |= category is UnicodeCategory.UppercaseLetter
                or UnicodeCategory.LowercaseLetter
                or UnicodeCategory.TitlecaseLetter
                or UnicodeCategory.OtherLetter;
            hasDigit |= category is UnicodeCategory.DecimalDigitNumber;
        }

        return hasLetter && hasDigit;
    }

    /// <summary>English letters, Arabic letters and diacritics (no tatweel, no Arabic digits or punctuation), space, hyphen, apostrophe.</summary>
    [GeneratedRegex(@"^[A-Za-z\u0621-\u063A\u0641-\u065F\u0670-\u06D3 '\-]+$")]
    private static partial Regex FullNameCharacters();

    /// <summary>Something before @, and a domain with a dot, without spaces or a second @.</summary>
    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailShape();

    /// <summary>Exactly 8 Western digits.</summary>
    [GeneratedRegex(@"^[0-9]{8}$")]
    private static partial Regex EightDigits();
}
