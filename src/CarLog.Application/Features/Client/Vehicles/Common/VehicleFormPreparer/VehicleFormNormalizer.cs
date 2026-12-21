using System.Text;
using System.Text.RegularExpressions;
using CarLog.Application.Common.Text;
using CarLog.Domain.Enums;

namespace CarLog.Application.Features.Client.Vehicles.Common.VehicleFormPreparer;

/// <summary>
/// Cleans the vehicle form before validation and before the plate uniqueness check (FR-8 plate rules, D-69).
/// </summary>
internal static partial class VehicleFormNormalizer
{
    /// <summary>The Arabic tatweel, ignored in plate letters.</summary>
    private const char Tatweel = '\u0640';

    /// <summary>The English plate letters and their Arabic pairs (FR-8).</summary>
    private static readonly Dictionary<char, char> EnglishPlateLetters = new()
    {
        ['A'] = 'ا', ['B'] = 'ب', ['J'] = 'ح', ['D'] = 'د', ['R'] = 'ر', ['S'] = 'س', ['X'] = 'ص', ['T'] = 'ط', ['E'] = 'ع',
        ['G'] = 'ق', ['K'] = 'ك', ['L'] = 'ل', ['Z'] = 'م', ['N'] = 'ن', ['H'] = 'ه', ['U'] = 'و', ['V'] = 'ى'
    };

    /// <summary>Typed Arabic, Persian and Urdu variants and the stored letter (FR-8 plate rule 2, D-77).</summary>
    private static readonly Dictionary<char, char> ArabicVariants = new()
    {
        ['أ'] = 'ا', ['إ'] = 'ا', ['آ'] = 'ا',
        ['\u06BE'] = 'ه', ['\u06C1'] = 'ه',
        ['ي'] = 'ى', ['\u06CC'] = 'ى',
        ['\u06A9'] = 'ك'
    };

    /// <summary>Returns the normalised form.</summary>
    public static VehicleForm Normalize(IVehicleInput input, string? transferCode) => new(
        input.MakeId,
        NormalizeText(input.MakeOtherName),
        input.ModelId,
        NormalizeText(input.ModelOtherName),
        input.ModelYear,
        NormalizePlateLetters(input.Plate?.Letters),
        NormalizePlateDigits(input.Plate?.Digits),
        input.Color,
        input.Color == VehicleColor.Other ? NormalizeText(input.ColorOtherName) : null,
        NormalizeText(input.Nickname),
        NormalizeVin(input.Vin),
        input.OdometerKm,
        input.EngineType,
        input.FuelGrade,
        NormalizeCode(transferCode));

    /// <summary>Trims and collapses spaces; empty becomes null.</summary>
    private static string? NormalizeText(string? value)
    {
        if (value is null)
        {
            return null;
        }

        var collapsed = Whitespace().Replace(value, " ").Trim();

        return collapsed.Length == 0 ? null : collapsed;
    }

    /// <summary>Maps English letters and variants to the stored Arabic letter, without spaces or tatweel.</summary>
    private static string NormalizePlateLetters(string? letters)
    {
        var builder = new StringBuilder();
        foreach (var character in letters ?? string.Empty)
        {
            // Spaces and the tatweel are only shape, not letters
            if (char.IsWhiteSpace(character) || character == Tatweel)
            {
                continue;
            }

            // English pair first, then the Arabic variant, else the letter as typed
            var upper = char.ToUpperInvariant(character);
            builder.Append(EnglishPlateLetters.TryGetValue(upper, out var english) ? english
                : ArabicVariants.TryGetValue(character, out var variant) ? variant
                : character);
        }

        return builder.ToString();
    }

    /// <summary>Western digits without spaces or leading zeros; only zeros becomes "0" so it can be refused.</summary>
    private static string NormalizePlateDigits(string? digits)
    {
        var cleaned = Whitespace().Replace(DigitConverter.ToWesternDigits(digits ?? string.Empty), string.Empty);
        var withoutLeadingZeros = cleaned.TrimStart('0');

        return cleaned.Length > 0 && withoutLeadingZeros.Length == 0 ? "0" : withoutLeadingZeros;
    }

    /// <summary>Trimmed and upper-cased; empty becomes null (D-53).</summary>
    private static string? NormalizeVin(string? vin)
    {
        var trimmed = DigitConverter.ToWesternDigits(vin ?? string.Empty).Trim().ToUpperInvariant();

        return trimmed.Length == 0 ? null : trimmed;
    }

    /// <summary>Western digits without spaces; empty becomes null.</summary>
    private static string? NormalizeCode(string? code)
    {
        var cleaned = Whitespace().Replace(DigitConverter.ToWesternDigits(code ?? string.Empty), string.Empty);

        return cleaned.Length == 0 ? null : cleaned;
    }

    /// <summary>Any run of white space.</summary>
    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();
}
