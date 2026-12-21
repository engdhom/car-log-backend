using CarLog.Application.Features.Client.Accounts.Common;

namespace CarLog.Application.Tests.Features.Client.Accounts;

/// <summary>Input cleaning before validation (D-13, D-28, D-32, D-41, D-44).</summary>
public sealed class InputNormalizerTests
{
    [Theory]
    [InlineData("٠١٢٣٤٥٦٧٨٩", "0123456789")]
    [InlineData("۰۱۲۳۴۵۶۷۸۹", "0123456789")]
    [InlineData("a١b۲", "a1b2")]
    public void ConvertDigits_turns_Arabic_and_Persian_digits_into_Western_D32(string input, string expected) =>
        Assert.Equal(expected, InputNormalizer.ConvertDigits(input));

    [Theory]
    [InlineData("  Ali٣@Carlog.TEST ", "ali3@carlog.test")]
    [InlineData(null, "")]
    public void NormalizeEmail_trims_converts_digits_and_lower_cases(string? input, string expected) =>
        Assert.Equal(expected, InputNormalizer.NormalizeEmail(input));

    [Theory]
    [InlineData("  عـــلي   أحمد ", "علي أحمد")]
    [InlineData("Ali\t\tAhmed", "Ali Ahmed")]
    [InlineData(null, "")]
    public void NormalizeFullName_removes_tatweel_and_collapses_spaces_D28(string? input, string expected) =>
        Assert.Equal(expected, InputNormalizer.NormalizeFullName(input));

    [Fact]
    public void NormalizePassword_keeps_spaces_digits_and_tatweel_D32()
    {
        const string password = " Ab١۲ـَ x ";

        Assert.Equal(password, InputNormalizer.NormalizePassword(password));
    }

    [Fact]
    public void NormalizePassword_applies_NFC_only_D41()
    {
        // Alef followed by a combining hamza above becomes the single letter أ
        Assert.Equal("\u0623bc12345", InputNormalizer.NormalizePassword("\u0627\u0654bc12345"));
    }

    /// <summary>
    /// Built in code and checked in one [Fact]: [InlineData] and serialised theory data both turn a lone half into U+FFFD.
    /// </summary>
    private static readonly string[] LoneSurrogatePasswords =
    {
        "abc" + (char)0xD800 + "defg1",
        "abc" + (char)0xDC00 + "defg1",
        "abcdefg1" + (char)0xD83D
    };

    [Fact]
    public void NormalizePassword_returns_a_lone_surrogate_unchanged_instead_of_throwing_D44()
    {
        Assert.All(LoneSurrogatePasswords, password => Assert.Contains(password, char.IsSurrogate));
        Assert.All(LoneSurrogatePasswords, password => Assert.Equal(password, InputNormalizer.NormalizePassword(password)));
    }

    [Fact]
    public void NormalizePassword_keeps_a_valid_surrogate_pair()
    {
        const string password = "Abc12345\ud83d\ude97";

        Assert.Equal(password, InputNormalizer.NormalizePassword(password));
    }

    [Theory]
    [InlineData(" ١٢٣٤ ٥٦٧٨ ", "12345678")]
    [InlineData("1234\t5678", "12345678")]
    public void NormalizeCode_converts_digits_and_removes_spaces(string input, string expected) =>
        Assert.Equal(expected, InputNormalizer.NormalizeCode(input));

    [Theory]
    [InlineData("+966 05-1234-5678", "+966512345678")]
    [InlineData("+966966512345678", "+966512345678")]
    [InlineData("+966٥١٢٣٤٥٦٧٨", "+966512345678")]
    [InlineData("+966 (51) 234 5678", "+966512345678")]
    [InlineData("+20 100 123 4567", "+201001234567")]
    [InlineData("", null)]
    [InlineData("  ", null)]
    [InlineData(null, null)]
    public void NormalizePhoneNumber_cleans_and_fixes_Saudi_prefixes_D13(string? input, string? expected) =>
        Assert.Equal(expected, InputNormalizer.NormalizePhoneNumber(input));
}
