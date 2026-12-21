using CarLog.Application.Common.Enums;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.Common.OneTimeCodeSender;

namespace CarLog.Application.Tests.Features.Client.Accounts;

/// <summary>Which code results a resend turns into 429 errors (FR-2 AC-4, D-34).</summary>
public sealed class CodeResendGuardTests
{
    [Theory]
    [InlineData(CodeDeliveryStatus.Sent)]
    [InlineData(CodeDeliveryStatus.SendFailed)]
    public void Sent_and_failed_sends_pass(CodeDeliveryStatus status) =>
        CodeResendGuard.ThrowIfRefused(new CodeIssueResult(status, 120));

    [Fact]
    public void The_cooldown_becomes_ResendCooldown_with_seconds()
    {
        var error = Assert.Throws<AppException>(() =>
            CodeResendGuard.ThrowIfRefused(new CodeIssueResult(CodeDeliveryStatus.PreviousCodeStillValid, 90)));

        Assert.Equal(AccountErrorCodes.ResendCooldown, error.Code);
        Assert.Equal(ErrorKind.TooManyRequests, error.Kind);
        Assert.Equal(90, error.Details["retryAfterSeconds"]);
    }

    [Theory]
    [InlineData(600, 10)]
    [InlineData(61, 2)]
    [InlineData(1, 1)]
    public void The_hourly_limit_becomes_HourlyCodeLimit_in_whole_minutes_rounded_up(int seconds, int expectedMinutes)
    {
        var error = Assert.Throws<AppException>(() =>
            CodeResendGuard.ThrowIfRefused(new CodeIssueResult(CodeDeliveryStatus.HourlyLimitReached, seconds)));

        Assert.Equal(AccountErrorCodes.HourlyCodeLimit, error.Code);
        Assert.Equal(expectedMinutes, error.Details["retryAfterMinutes"]);
    }
}
