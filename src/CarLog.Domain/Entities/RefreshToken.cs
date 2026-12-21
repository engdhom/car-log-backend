using CarLog.Domain.Common;
using CarLog.Domain.Enums;

namespace CarLog.Domain.Entities;

/// <summary>
/// One refresh token. A sign-in starts a family (one browser session); every refresh adds a token
/// to the same family and retires the previous one (D-8).
/// </summary>
public sealed class RefreshToken : BaseEntity
{
    /// <summary>Used by EF Core.</summary>
    private RefreshToken()
    {
    }

    /// <summary>The owner of the token.</summary>
    public Guid UserId { get; private set; }

    /// <summary>The session the token belongs to.</summary>
    public Guid FamilyId { get; private set; }

    /// <summary>The keyed hash of the token; the token itself is never stored.</summary>
    public string TokenHash { get; private set; } = string.Empty;

    /// <summary>When the token stops being accepted (UTC).</summary>
    public DateTime ExpiresAt { get; private set; }

    /// <summary>The token that replaced this one on refresh.</summary>
    public Guid? ReplacedByTokenId { get; private set; }

    /// <summary>When the token was revoked (UTC).</summary>
    public DateTime? RevokedAt { get; private set; }

    /// <summary>Why the token was revoked.</summary>
    public RefreshTokenRevocationReason? RevocationReason { get; private set; }

    /// <summary>Concurrency token, so the same token cannot be refreshed twice in parallel.</summary>
    public byte[] RowVersion { get; private set; } = [];

    /// <summary>Creates a token in a family.</summary>
    public static RefreshToken Create(Guid userId, Guid familyId, string tokenHash, DateTime expiresAt) => new()
    {
        UserId = userId,
        FamilyId = familyId,
        TokenHash = tokenHash,
        ExpiresAt = expiresAt
    };

    /// <summary>True when the token is neither revoked nor expired.</summary>
    public bool IsActive(DateTime now) => RevokedAt is null && ExpiresAt > now;

    /// <summary>Retires this token in favour of its replacement.</summary>
    public void Rotate(Guid replacementTokenId, DateTime now)
    {
        Revoke(RefreshTokenRevocationReason.Rotated, now);
        ReplacedByTokenId = replacementTokenId;
    }

    /// <summary>Revokes the token for the given reason.</summary>
    public void Revoke(RefreshTokenRevocationReason reason, DateTime now)
    {
        RevokedAt = now;
        RevocationReason = reason;
    }
}
