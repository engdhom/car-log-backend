namespace CarLog.Application.Features.Client.Accounts.Common;

/// <summary>
/// Stable business error codes of the account feature (docs/account-api-plan.md, section 2).
/// </summary>
public static class AccountErrorCodes
{
    /// <summary>The email belongs to a confirmed account (FR-1).</summary>
    public const string EmailAlreadyRegistered = "EmailAlreadyRegistered";

    /// <summary>The email is already confirmed (FR-2).</summary>
    public const string EmailAlreadyConfirmed = "EmailAlreadyConfirmed";

    /// <summary>The code does not match the active code.</summary>
    public const string CodeIncorrect = "CodeIncorrect";

    /// <summary>The code reached 5 wrong attempts.</summary>
    public const string CodeAttemptsExceeded = "CodeAttemptsExceeded";

    /// <summary>There is no valid code to check; a new one must be requested.</summary>
    public const string CodeExpired = "CodeExpired";

    /// <summary>A new code was requested before the 120-second cooldown ended.</summary>
    public const string ResendCooldown = "ResendCooldown";

    /// <summary>The hourly limit of 5 codes was reached.</summary>
    public const string HourlyCodeLimit = "HourlyCodeLimit";

    /// <summary>The email or the password is not correct (FR-3).</summary>
    public const string InvalidCredentials = "InvalidCredentials";

    /// <summary>The credentials are correct but the email is not confirmed (D-6).</summary>
    public const string EmailNotConfirmed = "EmailNotConfirmed";

    /// <summary>Sign-in is locked after 5 failures (D-7).</summary>
    public const string SignInLocked = "SignInLocked";

    /// <summary>The session is no longer valid.</summary>
    public const string SessionExpired = "SessionExpired";

    /// <summary>A location is not in the reference list or does not match its parent (FR-6).</summary>
    public const string InvalidLocation = "InvalidLocation";
}
