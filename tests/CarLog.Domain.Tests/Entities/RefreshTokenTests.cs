using CarLog.Domain.Entities;
using CarLog.Domain.Enums;

namespace CarLog.Domain.Tests.Entities;

/// <summary>Activity and rotation of a refresh token (FR-3, FR-4, D-8).</summary>
public sealed class RefreshTokenTests
{
    private static readonly DateTime Now = new(2026, 12, 21, 10, 0, 0, DateTimeKind.Utc);

    private static RefreshToken NewToken() =>
        RefreshToken.Create(Guid.NewGuid(), Guid.NewGuid(), "HASH", Now.AddDays(30));

    [Fact]
    public void A_new_token_is_active_until_it_expires()
    {
        var token = NewToken();

        Assert.True(token.IsActive(Now));
        Assert.True(token.IsActive(Now.AddDays(30).AddTicks(-1)));
        Assert.False(token.IsActive(Now.AddDays(30)));
    }

    [Fact]
    public void Rotate_revokes_the_token_and_points_to_its_replacement()
    {
        var token = NewToken();
        var replacementId = Guid.NewGuid();

        token.Rotate(replacementId, Now);

        Assert.False(token.IsActive(Now));
        Assert.Equal(RefreshTokenRevocationReason.Rotated, token.RevocationReason);
        Assert.Equal(replacementId, token.ReplacedByTokenId);
    }

    [Fact]
    public void A_revoked_token_is_not_active()
    {
        var token = NewToken();

        token.Revoke(RefreshTokenRevocationReason.SignedOut, Now);

        Assert.False(token.IsActive(Now));
        Assert.Equal(RefreshTokenRevocationReason.SignedOut, token.RevocationReason);
    }
}
