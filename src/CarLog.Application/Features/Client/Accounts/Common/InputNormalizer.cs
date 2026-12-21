using System.Text;
using System.Text.RegularExpressions;

namespace CarLog.Application.Features.Client.Accounts.Common;

/// <summary>
/// Cleans user input before validation, the same way in every account use case.
/// </summary>
internal static partial class InputNormalizer
{
    /// <summary>The Arabic tatweel, removed from names (D-28).</summary>
    private const char Tatweel = '\u0640';

    /// <summary>The Saudi country code.</summary>
    private const string SaudiCountryCode = "+966";

    /// <summary>Converts Arabic-Indic (٠-٩) and Persian (۰-۹) digits to 0-9 (D-32).</summary>
    public static string ConvertDigits(string value)
    {
        var builder = new StringBuilder(value.Length);
        foreach (var character in value)
        {
            // Both digit blocks are contiguous, so the offset gives the Western digit
            builder.Append(character switch
            {
                >= '\u0660' and <= '\u0669' => (char)('0' + (character - '\u0660')),
                >= '\u06F0' and <= '\u06F9' => (char)('0' + (character - '\u06F0')),
                _ => character
            });
        }

        return builder.ToString();
    }

    /// <summary>Trims, converts digits and lower-cases an email (FR-1, D-32).</summary>
    public static string NormalizeEmail(string? email) =>
        ConvertDigits(email ?? string.Empty).Trim().ToLowerInvariant();

    /// <summary>Removes tatweel, trims and collapses repeated spaces in a full name (FR-1, D-28).</summary>
    public static string NormalizeFullName(string? fullName) =>
        RepeatedWhitespace().Replace((fullName ?? string.Empty).Replace(Tatweel.ToString(), string.Empty), " ").Trim();

    /// <summary>
    /// Converts the password to Unicode NFC and nothing else (D-41). A lone surrogate half cannot be
    /// normalised, so the value is returned as it is and the validator rejects it (D-44).
    /// </summary>
    public static string NormalizePassword(string? password)
    {
        var value = password ?? string.Empty;

        return HasLoneSurrogate(value) ? value : value.Normalize(NormalizationForm.FormC);
    }

    /// <summary>True when a surrogate half is not part of a valid UTF-16 pair.</summary>
    private static bool HasLoneSurrogate(string value)
    {
        for (var index = 0; index < value.Length; index++)
        {
            // A valid pair is a high half followed by a low half; skip both
            if (char.IsHighSurrogate(value[index]) && index + 1 < value.Length && char.IsLowSurrogate(value[index + 1]))
            {
                index++;
                continue;
            }

            if (char.IsSurrogate(value[index]))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Converts digits and removes spaces from a one-time code (FR-2).</summary>
    public static string NormalizeCode(string? code) =>
        RemovableWhitespace().Replace(ConvertDigits(code ?? string.Empty), string.Empty);

    /// <summary>
    /// Converts digits, removes spaces and hyphens, and for +966 accepts 05XXXXXXXX and 9665XXXXXXXX
    /// after the code (FR-6, D-13). Empty input means no number.
    /// </summary>
    public static string? NormalizePhoneNumber(string? phoneNumber)
    {
        // Digits converted, separators removed
        var cleaned = PhoneSeparators().Replace(ConvertDigits(phoneNumber ?? string.Empty), string.Empty);
        if (cleaned.Length == 0)
        {
            return null;
        }

        // Saudi numbers: drop a repeated 966 or a leading trunk 0 after the country code
        if (cleaned.StartsWith(SaudiCountryCode, StringComparison.Ordinal))
        {
            var nationalNumber = cleaned[SaudiCountryCode.Length..];
            if (nationalNumber.StartsWith("966", StringComparison.Ordinal) && nationalNumber.Length == 12)
            {
                nationalNumber = nationalNumber[3..];
            }
            else if (nationalNumber.StartsWith('0'))
            {
                nationalNumber = nationalNumber[1..];
            }

            return SaudiCountryCode + nationalNumber;
        }

        return cleaned;
    }

    /// <summary>One or more whitespace characters.</summary>
    [GeneratedRegex(@"\s+")]
    private static partial Regex RepeatedWhitespace();

    /// <summary>Whitespace characters removed from codes.</summary>
    [GeneratedRegex(@"\s")]
    private static partial Regex RemovableWhitespace();

    /// <summary>Spaces, hyphens and brackets removed from phone numbers.</summary>
    [GeneratedRegex(@"[\s\-()]")]
    private static partial Regex PhoneSeparators();
}
