namespace CarLog.Domain.Users;

/// <summary>
/// Why a one-time code was cancelled before it was used.
/// </summary>
public enum OneTimeCodeRevocationReason
{
    /// <summary>A newer code was issued for the same user and purpose.</summary>
    ReplacedByNewCode,

    /// <summary>The code reached 5 wrong attempts (D-1).</summary>
    TooManyAttempts
}
