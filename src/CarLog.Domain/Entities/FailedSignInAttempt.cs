using CarLog.Domain.Common;

namespace CarLog.Domain.Entities;

/// <summary>
/// A failed sign-in for an email, registered or not, used for the temporary lock (D-7, D-35).
/// CreatedAt is the time of the attempt.
/// </summary>
public sealed class FailedSignInAttempt : BaseEntity
{
    /// <summary>Used by EF Core.</summary>
    private FailedSignInAttempt()
    {
    }

    /// <summary>The normalised email that was tried.</summary>
    public string Email { get; private set; } = string.Empty;

    /// <summary>When the attempt stopped counting (UTC), after a successful sign-in or reset.</summary>
    public DateTime? ClearedAt { get; private set; }

    /// <summary>Records a failed attempt.</summary>
    public static FailedSignInAttempt Record(string email) => new() { Email = email };

    /// <summary>Stops counting this attempt.</summary>
    public void Clear(DateTime now) => ClearedAt = now;
}
