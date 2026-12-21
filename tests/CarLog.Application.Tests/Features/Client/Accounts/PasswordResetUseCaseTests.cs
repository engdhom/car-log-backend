using CarLog.Application.Abstractions.Email;
using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Abstractions.Security;
using CarLog.Application.Common.Enums;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.Common.OneTimeCodeSender;
using CarLog.Application.Features.Client.Accounts.Common.OneTimeCodeVerifier;
using CarLog.Application.Features.Client.Accounts.RequestPasswordReset;
using CarLog.Application.Features.Client.Accounts.RequestPasswordReset.Dto;
using CarLog.Application.Features.Client.Accounts.ResendPasswordReset;
using CarLog.Application.Features.Client.Accounts.ResendPasswordReset.Dto;
using CarLog.Application.Features.Client.Accounts.ResetPassword;
using CarLog.Application.Features.Client.Accounts.ResetPassword.Dto;
using CarLog.Application.Tests.Support;
using CarLog.Domain.Entities;
using CarLog.Domain.Enums;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace CarLog.Application.Tests.Features.Client.Accounts;

/// <summary>Forgotten password: request, resend and reset (FR-7, D-18, D-20, D-21, D-22, D-70).</summary>
public sealed class PasswordResetUseCaseTests
{
    private const string NewPassword = "Qa-Reset-Pass-2026";

    private readonly IUserRepository users = Substitute.For<IUserRepository>();
    private readonly IRefreshTokenRepository refreshTokens = Substitute.For<IRefreshTokenRepository>();
    private readonly IFailedSignInAttemptRepository failedSignInAttempts = Substitute.For<IFailedSignInAttemptRepository>();
    private readonly IUnitOfWork unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IPasswordHasher passwordHasher = Substitute.For<IPasswordHasher>();
    private readonly IOneTimeCodeSender oneTimeCodeSender = Substitute.For<IOneTimeCodeSender>();
    private readonly IOneTimeCodeVerifier oneTimeCodeVerifier = Substitute.For<IOneTimeCodeVerifier>();
    private readonly IEmailSender emailSender = Substitute.For<IEmailSender>();
    private readonly FixedTimeProvider timeProvider = new(TestData.Now);

    public PasswordResetUseCaseTests()
    {
        passwordHasher.Hash(Arg.Any<string>()).Returns(call => "HASHED:" + call.Arg<string>());
        refreshTokens.GetActiveByUserAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns(new List<RefreshToken>());
        failedSignInAttempts.GetUnclearedAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(new List<FailedSignInAttempt>());
    }

    private User GivenUser(User user)
    {
        users.GetByEmailAsync(TestData.Email, Arg.Any<CancellationToken>()).Returns(user);

        return user;
    }

    // Request

    private RequestPasswordResetUseCase RequestUseCase() => new(users, oneTimeCodeSender, new RequestPasswordResetValidator());

    [Fact]
    public async Task A_request_for_an_existing_account_sends_a_reset_code()
    {
        var user = GivenUser(TestData.ConfirmedUser());

        await RequestUseCase().ExecuteAsync(new RequestPasswordResetInDto(TestData.Email));

        await oneTimeCodeSender.Received(1).IssueAsync(user, OneTimeCodePurpose.PasswordReset, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_request_for_an_unknown_email_sends_nothing_and_answers_the_same_D18()
    {
        var result = await RequestUseCase().ExecuteAsync(new RequestPasswordResetInDto("nobody@carlog.test"));

        Assert.NotNull(result);
        await oneTimeCodeSender.DidNotReceiveWithAnyArgs().IssueAsync(default!, default, default);
    }

    [Theory]
    [InlineData(CodeDeliveryStatus.PreviousCodeStillValid)]
    [InlineData(CodeDeliveryStatus.HourlyLimitReached)]
    [InlineData(CodeDeliveryStatus.SendFailed)]
    public async Task The_first_request_never_reveals_the_limits_D18(CodeDeliveryStatus status)
    {
        var user = GivenUser(TestData.ConfirmedUser());
        oneTimeCodeSender.IssueAsync(user, OneTimeCodePurpose.PasswordReset, Arg.Any<CancellationToken>()).Returns(new CodeIssueResult(status, 30));

        var result = await RequestUseCase().ExecuteAsync(new RequestPasswordResetInDto(TestData.Email));

        Assert.NotNull(result);
    }

    // Resend

    private ResendPasswordResetUseCase ResendUseCase() =>
        new(users, oneTimeCodeSender, new ResendPasswordResetValidator(), TestData.DefaultAccountOptions());

    [Fact]
    public async Task Resend_for_an_unknown_email_looks_like_a_first_send_D70()
    {
        var result = await ResendUseCase().ExecuteAsync(new ResendPasswordResetInDto("nobody@carlog.test"));

        Assert.Equal(new ResendPasswordResetOutDto(CodeDeliveryStatus.Sent, 120), result);
        await oneTimeCodeSender.DidNotReceiveWithAnyArgs().IssueAsync(default!, default, default);
    }

    [Fact]
    public async Task Resend_shows_the_hourly_limit_for_a_registered_email_FR7()
    {
        var user = GivenUser(TestData.ConfirmedUser());
        oneTimeCodeSender.IssueAsync(user, OneTimeCodePurpose.PasswordReset, Arg.Any<CancellationToken>())
            .Returns(new CodeIssueResult(CodeDeliveryStatus.HourlyLimitReached, 1500));

        var error = await TestData.ThrowsAppException(() => ResendUseCase().ExecuteAsync(new ResendPasswordResetInDto(TestData.Email)));

        Assert.Equal((AccountErrorCodes.HourlyCodeLimit, ErrorKind.TooManyRequests), (error.Code, error.Kind));
        Assert.Equal(25, error.Details["retryAfterMinutes"]);
    }

    // Reset

    private ResetPasswordUseCase ResetUseCase() =>
        new(users, refreshTokens, failedSignInAttempts, unitOfWork, passwordHasher, oneTimeCodeVerifier, emailSender,
            Options.Create(new SupportOptions { Email = "support@carlog.test" }), new ResetPasswordValidator(), timeProvider,
            NullLogger<ResetPasswordUseCase>.Instance);

    private static ResetPasswordInDto ResetInput(string code = "48213907", string password = NewPassword) =>
        new(TestData.Email, code, password, password);

    [Fact]
    public async Task A_right_code_sets_the_password_ends_every_session_clears_the_lock_and_saves_once_D20()
    {
        var user = GivenUser(TestData.ConfirmedUser());
        var phone = RefreshToken.Create(user.Id, Guid.NewGuid(), "A", TestData.Now.AddDays(1));
        var laptop = RefreshToken.Create(user.Id, Guid.NewGuid(), "B", TestData.Now.AddDays(1));
        var failure = FailedSignInAttempt.Record(TestData.Email);
        refreshTokens.GetActiveByUserAsync(user.Id, Arg.Any<CancellationToken>()).Returns([phone, laptop]);
        failedSignInAttempts.GetUnclearedAsync(TestData.Email, Arg.Any<CancellationToken>()).Returns([failure]);

        await ResetUseCase().ExecuteAsync(ResetInput(code: "٤٨٢١٣٩٠٧"));

        Assert.Equal("HASHED:" + NewPassword, user.PasswordHash);
        Assert.All([phone, laptop], token => Assert.Equal(RefreshTokenRevocationReason.PasswordReset, token.RevocationReason));
        Assert.Equal(TestData.Now, failure.ClearedAt);
        await oneTimeCodeVerifier.Received(1).VerifyAsync(user, OneTimeCodePurpose.PasswordReset, "48213907", Arg.Any<CancellationToken>());
        await unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Reset_confirms_an_unconfirmed_email_D21()
    {
        var user = GivenUser(TestData.UnconfirmedUser());

        await ResetUseCase().ExecuteAsync(ResetInput());

        Assert.True(user.IsEmailConfirmed);
    }

    [Fact]
    public async Task Reset_sends_the_change_notice_with_the_support_email_D22()
    {
        GivenUser(TestData.ConfirmedUser());

        await ResetUseCase().ExecuteAsync(ResetInput());

        await emailSender.Received(1).SendAsync(TestData.Email, "تم تغيير كلمة المرور في CarLog",
            Arg.Is<string>(body => body.Contains("support@carlog.test")), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_failed_notice_does_not_undo_the_reset()
    {
        var user = GivenUser(TestData.ConfirmedUser());
        emailSender.SendAsync(default!, default!, default!, default).ReturnsForAnyArgs(Task.FromException(new IOException("SMTP down")));

        await ResetUseCase().ExecuteAsync(ResetInput());

        Assert.Equal("HASHED:" + NewPassword, user.PasswordHash);
    }

    [Fact]
    public async Task A_wrong_code_changes_nothing()
    {
        var user = GivenUser(TestData.ConfirmedUser());
        oneTimeCodeVerifier.VerifyAsync(default!, default, default!, default)
            .ReturnsForAnyArgs(Task.FromException(new AppException(AccountErrorCodes.CodeIncorrect, ErrorKind.InvalidRequest)));

        await TestData.ThrowsAppException(() => ResetUseCase().ExecuteAsync(ResetInput(code: "11111111")));

        Assert.Equal("PASSWORD-HASH", user.PasswordHash);
        await unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
        await emailSender.DidNotReceiveWithAnyArgs().SendAsync(default!, default!, default!, default);
    }

    [Fact]
    public async Task An_unknown_email_is_answered_as_an_expired_code()
    {
        var error = await TestData.ThrowsAppException(() => ResetUseCase().ExecuteAsync(ResetInput()));

        Assert.Equal(AccountErrorCodes.CodeExpired, error.Code);
    }

    [Fact]
    public async Task The_new_password_follows_the_registration_rules()
    {
        var error = await Assert.ThrowsAsync<FluentValidation.ValidationException>(() => ResetUseCase().ExecuteAsync(ResetInput(password: "abcdefgh")));

        Assert.Contains(error.Errors, failure => failure.ErrorCode == ValidationRuleCodes.PasswordLetterAndDigit);
    }
}
