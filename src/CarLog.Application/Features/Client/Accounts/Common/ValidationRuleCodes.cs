namespace CarLog.Application.Features.Client.Accounts.Common;

/// <summary>
/// Rule codes returned per field in a ValidationFailed response; clients map them to text.
/// </summary>
public static class ValidationRuleCodes
{
    /// <summary>The full name is empty.</summary>
    public const string FullNameRequired = "FullNameRequired";

    /// <summary>The full name is not 2 to 100 characters.</summary>
    public const string FullNameLength = "FullNameLength";

    /// <summary>The full name has characters other than letters, spaces, hyphen and apostrophe.</summary>
    public const string FullNameLetters = "FullNameLetters";

    /// <summary>The email is empty.</summary>
    public const string EmailRequired = "EmailRequired";

    /// <summary>The email format is not valid or it is too long.</summary>
    public const string EmailFormat = "EmailFormat";

    /// <summary>The password is empty.</summary>
    public const string PasswordRequired = "PasswordRequired";

    /// <summary>The password is not 8 to 128 code points.</summary>
    public const string PasswordLength = "PasswordLength";

    /// <summary>The password contains a character that is not allowed (D-44).</summary>
    public const string PasswordForbiddenCharacter = "PasswordForbiddenCharacter";

    /// <summary>The password has no letter or no digit (D-37, D-38).</summary>
    public const string PasswordLetterAndDigit = "PasswordLetterAndDigit";

    /// <summary>The password equals the email (D-29).</summary>
    public const string PasswordEqualsEmail = "PasswordEqualsEmail";

    /// <summary>The confirmation does not match the password.</summary>
    public const string PasswordsDoNotMatch = "PasswordsDoNotMatch";

    /// <summary>The legal documents were not accepted (D-23).</summary>
    public const string LegalDocumentsNotAccepted = "LegalDocumentsNotAccepted";

    /// <summary>The code is empty.</summary>
    public const string CodeRequired = "CodeRequired";

    /// <summary>The code is not exactly 8 digits.</summary>
    public const string CodeFormat = "CodeFormat";

    /// <summary>The mobile number is not valid (D-13).</summary>
    public const string PhoneNumberInvalid = "PhoneNumberInvalid";

    /// <summary>The gender is not Male or Female.</summary>
    public const string GenderInvalid = "GenderInvalid";

    /// <summary>The refresh token is empty.</summary>
    public const string RefreshTokenRequired = "RefreshTokenRequired";
}
