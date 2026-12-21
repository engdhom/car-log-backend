using CarLog.Domain.Entities;
using CarLog.Domain.Enums;

namespace CarLog.Domain.Tests.Entities;

/// <summary>Attempts, expiry and revocation of a one-time code (FR-2, FR-7).</summary>
public sealed class OneTimeCodeTests
{
    private static readonly DateTime Now = new(2026, 12, 21, 10, 0, 0, DateTimeKind.Utc);

    private static OneTimeCode NewCode() =>
        OneTimeCode.Issue(Guid.NewGuid(), OneTimeCodePurpose.EmailConfirmation, "HASH", Now.AddMinutes(10));

    [Fact]
    public void A_new_code_has_five_attempts_and_is_active()
    {
        var code = NewCode();

        Assert.Equal(5, code.AttemptsLeft);
        Assert.Null(code.RevokedAt);
        Assert.Null(code.ConsumedAt);
        Assert.Null(code.SentAt);
    }

    [Fact]
    public void Four_wrong_attempts_leave_one_and_keep_the_code()
    {
        var code = NewCode();

        for (var attempt = 0; attempt < 4; attempt++)
        {
            code.RecordFailedAttempt(Now);
        }

        Assert.Equal(1, code.AttemptsLeft);
        Assert.Null(code.RevokedAt);
    }

    [Fact]
    public void The_fifth_wrong_attempt_revokes_the_code_for_too_many_attempts()
    {
        var code = NewCode();

        for (var attempt = 0; attempt < 5; attempt++)
        {
            code.RecordFailedAttempt(Now);
        }

        Assert.Equal(0, code.AttemptsLeft);
        Assert.Equal(Now, code.RevokedAt);
        Assert.Equal(OneTimeCodeRevocationReason.TooManyAttempts, code.RevocationReason);
    }

    [Fact]
    public void A_code_expires_exactly_at_its_expiry_time()
    {
        var code = NewCode();

        Assert.False(code.IsExpired(Now.AddMinutes(10).AddTicks(-1)));
        Assert.True(code.IsExpired(Now.AddMinutes(10)));
    }

    [Fact]
    public void Consume_and_mark_sent_record_their_times()
    {
        var code = NewCode();

        code.MarkSent(Now);
        code.Consume(Now.AddMinutes(1));

        Assert.Equal(Now, code.SentAt);
        Assert.Equal(Now.AddMinutes(1), code.ConsumedAt);
    }

    [Fact]
    public void Revoke_records_the_reason()
    {
        var code = NewCode();

        code.Revoke(OneTimeCodeRevocationReason.ReplacedByNewCode, Now);

        Assert.Equal(OneTimeCodeRevocationReason.ReplacedByNewCode, code.RevocationReason);
        Assert.Equal(Now, code.RevokedAt);
    }
}
