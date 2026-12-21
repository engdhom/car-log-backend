namespace CarLog.Domain.Enums;

/// <summary>
/// What a one-time code is for; a code of one purpose is never accepted for another (D-19).
/// </summary>
public enum OneTimeCodePurpose
{
    /// <summary>Confirming the email (FR-2).</summary>
    EmailConfirmation,

    /// <summary>Setting a new password (FR-7).</summary>
    PasswordReset
}
