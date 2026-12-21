using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.Register;
using CarLog.Application.Features.Client.Accounts.Register.Dto;

namespace CarLog.Application.Tests.Features.Client.Accounts;

/// <summary>
/// Field rules of registration (FR-1). The password rules are shared with reset (ValidNewPassword),
/// so they are covered once here. Inputs are given already normalised, as the use case does.
/// </summary>
public sealed class RegisterValidatorTests
{
    private const string Email = "ali@carlog.test";

    private readonly RegisterValidator validator = new();

    private static RegisterInDto Input(string? password = null, string fullName = "علي أحمد", string email = Email,
        string? confirmPassword = null, bool accepted = true)
    {
        var chosen = password ?? "Qa-Pass-2026";

        return new RegisterInDto(fullName, email, chosen, confirmPassword ?? chosen, accepted);
    }

    /// <summary>The rule codes reported for one field.</summary>
    private string[] CodesFor(RegisterInDto input, string propertyName) =>
        validator.Validate(input).Errors
            .Where(failure => failure.PropertyName == propertyName)
            .Select(failure => failure.ErrorCode)
            .ToArray();

    [Fact]
    public void A_complete_valid_input_passes() =>
        Assert.True(validator.Validate(Input()).IsValid);

    // Password rule 1 to 5, in the D-43 order; each field reports only its first failing rule

    [Theory]
    [InlineData("", ValidationRuleCodes.PasswordRequired)]
    [InlineData("Ab12345", ValidationRuleCodes.PasswordLength)]
    [InlineData("Ab1\u0000defg", ValidationRuleCodes.PasswordForbiddenCharacter)]
    [InlineData("abcdefgh", ValidationRuleCodes.PasswordLetterAndDigit)]
    [InlineData("12345678", ValidationRuleCodes.PasswordLetterAndDigit)]
    public void Password_reports_its_first_failing_rule(string password, string expectedCode) =>
        Assert.Equal([expectedCode], CodesFor(Input(password), nameof(RegisterInDto.Password)));

    [Fact]
    public void A_short_password_with_a_forbidden_character_reports_length_first_D43() =>
        Assert.Equal([ValidationRuleCodes.PasswordLength], CodesFor(Input("a1\u200b"), nameof(RegisterInDto.Password)));

    [Fact]
    public void Length_is_counted_in_code_points_D37()
    {
        // Four car emojis are 8 UTF-16 units but only 4 code points, plus "a1" = 6 code points
        const string sixCodePoints = "a1\ud83d\ude97\ud83d\ude97\ud83d\ude97\ud83d\ude97";

        Assert.Equal([ValidationRuleCodes.PasswordLength], CodesFor(Input(sixCodePoints), nameof(RegisterInDto.Password)));
    }

    [Fact]
    public void Exactly_128_code_points_pass_and_129_fail_D37_D42()
    {
        var maximum = "a1" + new string('b', 126);

        Assert.Empty(CodesFor(Input(maximum), nameof(RegisterInDto.Password)));
        Assert.Equal([ValidationRuleCodes.PasswordLength], CodesFor(Input(maximum + "c"), nameof(RegisterInDto.Password)));
    }

    [Theory]
    [InlineData("Abcdef1\u0009")]   // Cc tab
    [InlineData("Abcdef1\u00ad")]   // Cf soft hyphen
    [InlineData("Abcdef1\u200b")]   // Cf zero-width space
    [InlineData("Abcdef1\u2028")]   // Zl
    [InlineData("Abcdef1\u2029")]   // Zp
    [InlineData("Abcdef1\ue000")]   // Co
    [InlineData("Abcdef1\udb80\udc00")] // Co, plane 15 (U+F0000)
    public void Forbidden_categories_are_refused_D44(string password) =>
        Assert.Equal([ValidationRuleCodes.PasswordForbiddenCharacter], CodesFor(Input(password), nameof(RegisterInDto.Password)));

    /// <summary>
    /// Lone surrogate halves (Cs). Built in code and checked in one [Fact]: an [InlineData] argument is stored
    /// as UTF-8, and xUnit serialises theory data, so both turn a lone half into U+FFFD before the test runs.
    /// </summary>
    private static readonly string[] LoneSurrogatePasswords =
    {
        "Abcdef1" + (char)0xD800,
        "Abcdef1" + (char)0xDC00,
        (char)0xDBFF + "Abcdef1x",
        "Abc" + (char)0xDC00 + (char)0xD800 + "def1"
    };

    [Fact]
    public void Lone_surrogates_are_refused_as_forbidden_not_crashing_D44()
    {
        Assert.All(LoneSurrogatePasswords, password => Assert.Contains(password, char.IsSurrogate));
        Assert.All(LoneSurrogatePasswords, password =>
            Assert.Equal([ValidationRuleCodes.PasswordForbiddenCharacter], CodesFor(Input(password), nameof(RegisterInDto.Password))));
    }

    [Theory]
    [InlineData("Abc 1234 ")]       // Zs spaces, also leading and trailing
    [InlineData("Ab1\u00a0\u3000xyz")] // other Zs
    [InlineData("كلمة١٢٣٤")]        // Arabic letters with Arabic-Indic Nd digits
    [InlineData("Abc12345\ud83d\ude97")] // emoji (So) in a valid pair
    [InlineData("Abc1234\u0378")]   // Cn, not checked (D-44)
    [InlineData("Abc1234\ufe0f")]   // Mn variation selector
    [InlineData("!@#$%^&*a1")]
    public void Allowed_characters_pass_D44(string password) =>
        Assert.Empty(CodesFor(Input(password), nameof(RegisterInDto.Password)));

    [Theory]
    [InlineData("ــــــــ1")] // tatweel is Lm, not a letter for rule 4 (D-38)
    [InlineData("ⅫⅫⅫⅫabcd")]                        // Nl numerals are not decimal digits
    public void Tatweel_and_letter_numbers_do_not_satisfy_letter_and_digit_D38(string password) =>
        Assert.Equal([ValidationRuleCodes.PasswordLetterAndDigit], CodesFor(Input(password), nameof(RegisterInDto.Password)));

    [Fact]
    public void Password_equal_to_email_ignores_case_D29() =>
        Assert.Equal([ValidationRuleCodes.PasswordEqualsEmail],
            CodesFor(Input("Ali1@Carlog.test", email: "ali1@carlog.test"), nameof(RegisterInDto.Password)));

    [Fact]
    public void Confirmation_must_match_exactly_D3() =>
        Assert.Equal([ValidationRuleCodes.PasswordsDoNotMatch],
            CodesFor(Input("Qa-Pass-2026", confirmPassword: "Qa-Pass-2026 "), nameof(RegisterInDto.ConfirmPassword)));

    [Fact]
    public void Legal_documents_must_be_accepted_D23() =>
        Assert.Equal([ValidationRuleCodes.LegalDocumentsNotAccepted],
            CodesFor(Input(accepted: false), nameof(RegisterInDto.HasAcceptedLegalDocuments)));

    // Full name (FR-1, D-28)

    [Theory]
    [InlineData("", ValidationRuleCodes.FullNameRequired)]
    [InlineData("ع", ValidationRuleCodes.FullNameLength)]
    [InlineData("علي٣", ValidationRuleCodes.FullNameLetters)]
    [InlineData("Ali 3", ValidationRuleCodes.FullNameLetters)]
    [InlineData("علي، أحمد", ValidationRuleCodes.FullNameLetters)]
    [InlineData("Ali_Ahmed", ValidationRuleCodes.FullNameLetters)]
    public void Full_name_reports_its_first_failing_rule(string fullName, string expectedCode) =>
        Assert.Equal([expectedCode], CodesFor(Input(fullName: fullName), nameof(RegisterInDto.FullName)));

    [Fact]
    public void Full_name_of_101_characters_is_too_long() =>
        Assert.Equal([ValidationRuleCodes.FullNameLength], CodesFor(Input(fullName: new string('a', 101)), nameof(RegisterInDto.FullName)));

    [Theory]
    [InlineData("عبدُالله بن أحمد")]
    [InlineData("O'Neil Smith-Jones")]
    [InlineData("لؤي")]
    public void Arabic_with_diacritics_and_English_with_hyphen_or_apostrophe_pass(string fullName) =>
        Assert.Empty(CodesFor(Input(fullName: fullName), nameof(RegisterInDto.FullName)));

    // Email (FR-1)

    [Theory]
    [InlineData("", ValidationRuleCodes.EmailRequired)]
    [InlineData("ali", ValidationRuleCodes.EmailFormat)]
    [InlineData("ali@carlog", ValidationRuleCodes.EmailFormat)]
    [InlineData("ali@@carlog.test", ValidationRuleCodes.EmailFormat)]
    [InlineData("a li@carlog.test", ValidationRuleCodes.EmailFormat)]
    public void Email_reports_its_first_failing_rule(string email, string expectedCode) =>
        Assert.Equal([expectedCode], CodesFor(Input(email: email), nameof(RegisterInDto.Email)));

    [Fact]
    public void Email_longer_than_256_characters_is_refused()
    {
        var email = new string('a', 245) + "@carlog.test";

        Assert.Equal(257, email.Length);
        Assert.Equal([ValidationRuleCodes.EmailFormat], CodesFor(Input(email: email), nameof(RegisterInDto.Email)));
    }
}
