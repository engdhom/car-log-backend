using CarLog.Application.Abstractions.Email;
using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Abstractions.Security;
using CarLog.Application.Common.Enums;
using CarLog.Application.Features.Client.Accounts.Common.OneTimeCodeSender;
using CarLog.Application.Tests.Support;
using CarLog.Domain.Entities;
using CarLog.Domain.Enums;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace CarLog.Application.Tests.Features.Client.Accounts;

/// <summary>Cooldown, hourly limit, replacement and delivery of one-time codes (D-1, D-25, D-34, FR-2).</summary>
public sealed class OneTimeCodeSenderTests
{
    private const string GeneratedCode = "48213907";

    private readonly IOneTimeCodeRepository oneTimeCodes = Substitute.For<IOneTimeCodeRepository>();
    private readonly IUnitOfWork unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly ISecretGenerator secretGenerator = Substitute.For<ISecretGenerator>();
    private readonly ISecretHasher secretHasher = Substitute.For<ISecretHasher>();
    private readonly IEmailSender emailSender = Substitute.For<IEmailSender>();
    private readonly FixedTimeProvider timeProvider = new(TestData.Now);
    private readonly User user = TestData.UnconfirmedUser();
    private readonly OneTimeCodeSender sender;

    public OneTimeCodeSenderTests()
    {
        secretGenerator.GenerateOneTimeCode().Returns(GeneratedCode);
        secretHasher.Hash(Arg.Any<string>()).Returns(call => "HASH:" + call.Arg<string>());
        GivenCreatedTimes();
        sender = new OneTimeCodeSender(oneTimeCodes, unitOfWork, secretGenerator, secretHasher, emailSender,
            TestData.DefaultAccountOptions(), timeProvider, NullLogger<OneTimeCodeSender>.Instance);
    }

    private OneTimeCode GivenLatestCode(TimeSpan age)
    {
        var code = OneTimeCode.Issue(user.Id, OneTimeCodePurpose.EmailConfirmation, "OLD", TestData.Now - age + TimeSpan.FromMinutes(10))
            .CreatedAt(TestData.Now - age);
        oneTimeCodes.GetLatestAsync(user.Id, OneTimeCodePurpose.EmailConfirmation, Arg.Any<CancellationToken>()).Returns(code);

        return code;
    }

    private void GivenCreatedTimes(params TimeSpan[] ages) =>
        oneTimeCodes.GetCreatedTimesSinceAsync(user.Id, Arg.Any<OneTimeCodePurpose>(), Arg.Any<DateTime>(), Arg.Any<CancellationToken>())
            .Returns(ages.Select(age => TestData.Now - age).OrderBy(time => time).ToList());

    [Fact]
    public async Task A_first_code_is_stored_hashed_sent_and_marked_sent()
    {
        var result = await sender.IssueAsync(user, OneTimeCodePurpose.EmailConfirmation);

        Assert.Equal(new CodeIssueResult(CodeDeliveryStatus.Sent, 120), result);
        await oneTimeCodes.Received(1).AddAsync(
            Arg.Is<OneTimeCode>(code => code.CodeHash == "HASH:" + GeneratedCode
                && code.ExpiresAt == TestData.Now.AddMinutes(10)
                && code.SentAt == TestData.Now
                && code.UserId == user.Id),
            Arg.Any<CancellationToken>());
        await emailSender.Received(1).SendAsync(
            TestData.Email,
            "رمز تأكيد بريدك الإلكتروني في CarLog",
            Arg.Is<string>(body => body.Contains(GeneratedCode) && body.Contains("10 دقائق") && !body.Contains("http")),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task The_reset_code_uses_the_reset_subject()
    {
        await sender.IssueAsync(user, OneTimeCodePurpose.PasswordReset);

        await emailSender.Received(1).SendAsync(TestData.Email, "رمز استعادة كلمة المرور في CarLog",
            Arg.Is<string>(body => body.Contains(GeneratedCode)), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Inside_the_cooldown_no_code_is_made_and_the_remaining_seconds_are_returned_D1()
    {
        GivenLatestCode(TimeSpan.FromSeconds(30));

        var result = await sender.IssueAsync(user, OneTimeCodePurpose.EmailConfirmation);

        Assert.Equal(new CodeIssueResult(CodeDeliveryStatus.PreviousCodeStillValid, 90), result);
        await oneTimeCodes.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
        await emailSender.DidNotReceiveWithAnyArgs().SendAsync(default!, default!, default!, default);
    }

    [Fact]
    public async Task Remaining_seconds_are_rounded_up()
    {
        GivenLatestCode(TimeSpan.FromMilliseconds(400));

        var result = await sender.IssueAsync(user, OneTimeCodePurpose.EmailConfirmation);

        Assert.Equal(120, result.ResendAvailableInSeconds);
    }

    [Fact]
    public async Task A_code_that_failed_to_send_still_starts_the_cooldown_D25()
    {
        var unsent = GivenLatestCode(TimeSpan.FromSeconds(10));
        Assert.Null(unsent.SentAt);

        var result = await sender.IssueAsync(user, OneTimeCodePurpose.EmailConfirmation);

        Assert.Equal(CodeDeliveryStatus.PreviousCodeStillValid, result.Status);
    }

    [Fact]
    public async Task Exactly_120_seconds_later_a_new_code_replaces_the_active_one()
    {
        var previous = GivenLatestCode(TimeSpan.FromSeconds(120));

        var result = await sender.IssueAsync(user, OneTimeCodePurpose.EmailConfirmation);

        Assert.Equal(CodeDeliveryStatus.Sent, result.Status);
        Assert.Equal(OneTimeCodeRevocationReason.ReplacedByNewCode, previous.RevocationReason);
        Assert.Equal(TestData.Now, previous.RevokedAt);
    }

    [Fact]
    public async Task A_used_previous_code_is_not_revoked_again()
    {
        var previous = GivenLatestCode(TimeSpan.FromMinutes(5));
        previous.Consume(TestData.Now.AddMinutes(-4));

        await sender.IssueAsync(user, OneTimeCodePurpose.EmailConfirmation);

        Assert.Null(previous.RevokedAt);
    }

    [Fact]
    public async Task Five_codes_in_the_last_hour_reach_the_hourly_limit_D34()
    {
        GivenLatestCode(TimeSpan.FromMinutes(5));
        GivenCreatedTimes(TimeSpan.FromMinutes(50), TimeSpan.FromMinutes(40), TimeSpan.FromMinutes(30), TimeSpan.FromMinutes(20), TimeSpan.FromMinutes(5));

        var result = await sender.IssueAsync(user, OneTimeCodePurpose.EmailConfirmation);

        // The oldest of the five leaves the window in 10 minutes
        Assert.Equal(new CodeIssueResult(CodeDeliveryStatus.HourlyLimitReached, 600), result);
        await emailSender.DidNotReceiveWithAnyArgs().SendAsync(default!, default!, default!, default);
    }

    [Fact]
    public async Task Four_codes_in_the_last_hour_still_allow_a_fifth()
    {
        GivenLatestCode(TimeSpan.FromMinutes(5));
        GivenCreatedTimes(TimeSpan.FromMinutes(50), TimeSpan.FromMinutes(40), TimeSpan.FromMinutes(30), TimeSpan.FromMinutes(5));

        var result = await sender.IssueAsync(user, OneTimeCodePurpose.EmailConfirmation);

        Assert.Equal(CodeDeliveryStatus.Sent, result.Status);
    }

    [Fact]
    public async Task The_hourly_window_starts_one_hour_back()
    {
        await sender.IssueAsync(user, OneTimeCodePurpose.EmailConfirmation);

        await oneTimeCodes.Received(1).GetCreatedTimesSinceAsync(user.Id, OneTimeCodePurpose.EmailConfirmation,
            TestData.Now.AddHours(-1), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_failed_email_keeps_the_code_unsent_and_reports_SendFailed()
    {
        emailSender.SendAsync(default!, default!, default!, default).ReturnsForAnyArgs(Task.FromException(new IOException("SMTP down")));

        var result = await sender.IssueAsync(user, OneTimeCodePurpose.EmailConfirmation);

        Assert.Equal(new CodeIssueResult(CodeDeliveryStatus.SendFailed, 120), result);
        await oneTimeCodes.Received(1).AddAsync(Arg.Is<OneTimeCode>(code => code.SentAt == null), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_cancelled_request_is_not_reported_as_SendFailed()
    {
        emailSender.SendAsync(default!, default!, default!, default).ReturnsForAnyArgs(Task.FromException(new OperationCanceledException()));

        await Assert.ThrowsAsync<OperationCanceledException>(() => sender.IssueAsync(user, OneTimeCodePurpose.EmailConfirmation));
    }
}
