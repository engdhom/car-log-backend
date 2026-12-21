using CarLog.Domain.Common;
using CarLog.Domain.Enums;

namespace CarLog.Domain.Entities;

/// <summary>
/// An 8-digit one-time code sent to a user's email for one purpose (D-1, D-19).
/// </summary>
public sealed class OneTimeCode : BaseEntity
{
    /// <summary>Wrong attempts after which the code is cancelled (D-1).</summary>
    public const int MaxFailedAttempts = 5;

    /// <summary>Used by EF Core.</summary>
    private OneTimeCode()
    {
    }

    /// <summary>The owner of the code.</summary>
    public Guid UserId { get; private set; }

    /// <summary>What the code is for.</summary>
    public OneTimeCodePurpose Purpose { get; private set; }

    /// <summary>The keyed hash of the code; the code itself is never stored.</summary>
    public string CodeHash { get; private set; } = string.Empty;

    /// <summary>When the code stops being accepted (UTC).</summary>
    public DateTime ExpiresAt { get; private set; }

    /// <summary>When the email was sent (UTC); null means sending failed.</summary>
    public DateTime? SentAt { get; private set; }

    /// <summary>Wrong attempts on this code, from 0 to 5.</summary>
    public int FailedAttemptCount { get; private set; }

    /// <summary>When the code was used successfully (UTC).</summary>
    public DateTime? ConsumedAt { get; private set; }

    /// <summary>When the code was cancelled before use (UTC).</summary>
    public DateTime? RevokedAt { get; private set; }

    /// <summary>Why the code was cancelled.</summary>
    public OneTimeCodeRevocationReason? RevocationReason { get; private set; }

    /// <summary>Concurrency token, so parallel wrong attempts cannot pass the limit.</summary>
    public byte[] RowVersion { get; private set; } = [];

    /// <summary>Attempts left before the code is cancelled.</summary>
    public int AttemptsLeft => MaxFailedAttempts - FailedAttemptCount;

    /// <summary>Creates a new active code.</summary>
    public static OneTimeCode Issue(Guid userId, OneTimeCodePurpose purpose, string codeHash, DateTime expiresAt) => new()
    {
        UserId = userId,
        Purpose = purpose,
        CodeHash = codeHash,
        ExpiresAt = expiresAt
    };

    /// <summary>True when the code is past its validity.</summary>
    public bool IsExpired(DateTime now) => ExpiresAt <= now;

    /// <summary>Records that the email was sent.</summary>
    public void MarkSent(DateTime now) => SentAt = now;

    /// <summary>Counts a wrong attempt and cancels the code at the limit.</summary>
    public void RecordFailedAttempt(DateTime now)
    {
        FailedAttemptCount++;

        // The fifth wrong attempt cancels the code
        if (FailedAttemptCount >= MaxFailedAttempts)
        {
            Revoke(OneTimeCodeRevocationReason.TooManyAttempts, now);
        }
    }

    /// <summary>Marks the code as used so it cannot be used again.</summary>
    public void Consume(DateTime now) => ConsumedAt = now;

    /// <summary>Cancels the code before use.</summary>
    public void Revoke(OneTimeCodeRevocationReason reason, DateTime now)
    {
        RevokedAt = now;
        RevocationReason = reason;
    }
}
