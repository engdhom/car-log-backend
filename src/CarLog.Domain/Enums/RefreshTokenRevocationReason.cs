namespace CarLog.Domain.Enums;

/// <summary>
/// Why a refresh token stopped being valid.
/// </summary>
public enum RefreshTokenRevocationReason
{
    /// <summary>Replaced by a new token on refresh (D-8).</summary>
    Rotated,

    /// <summary>The user signed out of this browser (FR-4).</summary>
    SignedOut,

    /// <summary>A new password was set, so every session ends (D-20).</summary>
    PasswordReset,

    /// <summary>An already rotated token was used again, so its family ends.</summary>
    ReuseDetected
}
