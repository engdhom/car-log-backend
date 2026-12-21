using System.Text;

namespace CarLog.Application.Common.Text;

/// <summary>
/// Converts Arabic-Indic (٠-٩) and Persian (۰-۹) digits to 0-9 in every numeric input (D-32).
/// </summary>
internal static class DigitConverter
{
    /// <summary>Returns the value with Western digits; other characters stay as they are.</summary>
    public static string ToWesternDigits(string value)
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
}
