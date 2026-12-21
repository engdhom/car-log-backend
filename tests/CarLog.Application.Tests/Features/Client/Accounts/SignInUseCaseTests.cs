using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Abstractions.Security;
using CarLog.Application.Common.Enums;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.Common.OneTimeCodeSender;
using CarLog.Application.Features.Client.Accounts.Common.SessionIssuer;
using CarLog.Application.Features.Client.Accounts.SignIn;
using CarLog.Application.Features.Client.Accounts.SignIn.Dto;
using CarLog.Application.Tests.Support;
using CarLog.Domain.Entities;
using CarLog.Domain.Enums;
using FluentValidation;
using NSubstitute;

namespace CarLog.Application.Tests.Features.Client.Accounts;

/// <summary>Sign-in, the D-7 lock and the unconfirmed path (FR-3, D-6, D-7, D-26, D-42).</summary>
public sealed class SignInUseCaseTests
{
    private readonly IUserRepository users = Substitute.For<IUserRepository>();
    private readonly IFailedSignInAttemptRepository failedSignInAttempts = Substitute.For<IFailedSignInAttemptRepository>();
    private readonly IUnitOfWork unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IPasswordHasher passwordHasher = Substitute.For<IPasswordHasher>();
    private readonly IOneTimeCodeSender oneTimeCodeSender = Substitute.For<IOneTimeCodeSender>();
    private readonly ISessionIssuer sessionIssuer = Substitute.For<ISessionIssuer>();
    private readonly FixedTimeProvider timeProvider = new(TestData.Now);
    private readonly SignInUseCase useCase;

    public SignInUseCaseTests()
    {
        passwordHasher.Verify("PASSWORD-HASH", TestData.Password).Returns(true);
        // No failures unless a test says so
        failedSignInAttempts.GetLatestUnclearedTimesAsync(Arg.Any<string>(), Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns(new List<DateTime>());
        sessionIssuer.IssueAsync(Arg.Any<Guid>(), Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns(new IssuedSession(Guid.NewGuid(), "ACCESS", TestData.Now.AddHours(1), "REFRESH", TestData.Now.AddDays(30)));
        useCase = new SignInUseCase(users, failedSignInAttempts, unitOfWork, passwordHasher, oneTimeCodeSender, sessionIssuer,
            new SignInValidator(), TestData.DefaultAccountOptions(), timeProvider);
    }

    private User GivenUser(User user)
    {
        users.GetByEmailAsync(TestData.Email, Arg.Any<CancellationToken>()).Returns(user);

        return user;
    }

    /// <summary>The uncleared failures, newest first, as the repository returns them.</summary>
    private void GivenFailuresMinutesAgo(params double[] minutesAgo) =>
        failedSignInAttempts.GetLatestUnclearedTimesAsync(TestData.Email, AccountRules.MaxFailedSignIns, Arg.Any<CancellationToken>())
            .Returns(minutesAgo.Order().Select(minutes => TestData.Now.AddMinutes(-minutes)).ToList());

    private Task<SignInOutDto> SignIn(string email = TestData.Email, string password = TestData.Password) =>
        useCase.ExecuteAsync(new SignInInDto(email, password));

    [Fact]
    public async Task Right_credentials_issue_a_new_session_family_and_clear_the_failures_D26()
    {
        var user = GivenUser(TestData.ConfirmedUser());
        var oldFailure = FailedSignInAttempt.Record(TestData.Email);
        failedSignInAttempts.GetUnclearedAsync(TestData.Email, Arg.Any<CancellationToken>()).Returns([oldFailure]);

        var result = await SignIn();

        Assert.Equal("ACCESS", result.AccessToken);
        Assert.Equal("REFRESH", result.RefreshToken);
        Assert.Equal(TestData.Now, oldFailure.ClearedAt);
        await sessionIssuer.Received(1).IssueAsync(user.Id, Arg.Is<Guid>(familyId => familyId != Guid.Empty), Arg.Any<CancellationToken>());
        await unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task The_email_is_normalised_before_the_lookup()
    {
        GivenUser(TestData.ConfirmedUser());

        await SignIn(email: "  ALI@Carlog.TEST ");

        await users.Received(1).GetByEmailAsync(TestData.Email, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_wrong_password_and_an_unknown_email_give_the_same_error_and_are_both_recorded()
    {
        GivenUser(TestData.ConfirmedUser());

        var wrongPassword = await TestData.ThrowsAppException(() => SignIn(password: "Wrong-Pass-1"));
        var unknownEmail = await TestData.ThrowsAppException(() => SignIn(email: "nobody@carlog.test"));

        Assert.Equal((AccountErrorCodes.InvalidCredentials, ErrorKind.Unauthorized), (wrongPassword.Code, wrongPassword.Kind));
        Assert.Equal((AccountErrorCodes.InvalidCredentials, ErrorKind.Unauthorized), (unknownEmail.Code, unknownEmail.Kind));
        Assert.Empty(unknownEmail.Details);
        await failedSignInAttempts.Received(1).AddAsync(Arg.Is<FailedSignInAttempt>(attempt => attempt.Email == TestData.Email), Arg.Any<CancellationToken>());
        await failedSignInAttempts.Received(1).AddAsync(Arg.Is<FailedSignInAttempt>(attempt => attempt.Email == "nobody@carlog.test"), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_password_over_128_code_points_is_refused_without_hashing_D42()
    {
        GivenUser(TestData.ConfirmedUser());

        var error = await TestData.ThrowsAppException(() => SignIn(password: "a1" + new string('b', 127)));

        Assert.Equal(AccountErrorCodes.InvalidCredentials, error.Code);
        passwordHasher.DidNotReceiveWithAnyArgs().Verify(default!, default!);
    }

    [Fact]
    public async Task Right_credentials_on_an_unconfirmed_account_send_a_code_and_answer_403_D6()
    {
        var user = GivenUser(TestData.UnconfirmedUser());
        oneTimeCodeSender.IssueAsync(user, OneTimeCodePurpose.EmailConfirmation, Arg.Any<CancellationToken>())
            .Returns(new CodeIssueResult(CodeDeliveryStatus.PreviousCodeStillValid, 75));

        var error = await TestData.ThrowsAppException(() => SignIn());

        Assert.Equal((AccountErrorCodes.EmailNotConfirmed, ErrorKind.Forbidden), (error.Code, error.Kind));
        Assert.Equal("PreviousCodeStillValid", error.Details["codeDeliveryStatus"]);
        Assert.Equal(75, error.Details["resendAvailableInSeconds"]);
        await sessionIssuer.DidNotReceiveWithAnyArgs().IssueAsync(default, default, default);
    }

    [Fact]
    public async Task A_wrong_password_on_an_unconfirmed_account_does_not_reveal_it_is_unconfirmed()
    {
        GivenUser(TestData.UnconfirmedUser());

        var error = await TestData.ThrowsAppException(() => SignIn(password: "Wrong-Pass-1"));

        Assert.Equal(AccountErrorCodes.InvalidCredentials, error.Code);
        await oneTimeCodeSender.DidNotReceiveWithAnyArgs().IssueAsync(default!, default, default);
    }

    [Fact]
    public async Task Five_failures_within_15_minutes_lock_even_the_right_password_D7()
    {
        GivenUser(TestData.ConfirmedUser());
        GivenFailuresMinutesAgo(1, 2, 3, 4, 5);

        var error = await TestData.ThrowsAppException(() => SignIn());

        Assert.Equal((AccountErrorCodes.SignInLocked, ErrorKind.TooManyRequests), (error.Code, error.Kind));
        // The lock is 15 minutes from the newest failure, a minute ago
        Assert.Equal(14, error.Details["retryAfterMinutes"]);
        await failedSignInAttempts.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
        passwordHasher.DidNotReceiveWithAnyArgs().Verify(default!, default!);
    }

    [Fact]
    public async Task An_unregistered_email_is_locked_the_same_way()
    {
        GivenFailuresMinutesAgo(1, 2, 3, 4, 5);

        var error = await TestData.ThrowsAppException(() => SignIn());

        Assert.Equal(AccountErrorCodes.SignInLocked, error.Code);
    }

    [Fact]
    public async Task Retry_minutes_are_rounded_up()
    {
        GivenUser(TestData.ConfirmedUser());
        GivenFailuresMinutesAgo(0.5, 2, 3, 4, 5);

        var error = await TestData.ThrowsAppException(() => SignIn());

        Assert.Equal(15, error.Details["retryAfterMinutes"]);
    }

    [Fact]
    public async Task Five_failures_spread_over_more_than_15_minutes_do_not_lock()
    {
        GivenUser(TestData.ConfirmedUser());
        GivenFailuresMinutesAgo(1, 5, 10, 14, 16.5);

        var result = await SignIn();

        Assert.Equal("ACCESS", result.AccessToken);
    }

    [Fact]
    public async Task Five_failures_exactly_15_minutes_apart_still_lock()
    {
        GivenUser(TestData.ConfirmedUser());
        GivenFailuresMinutesAgo(1, 4, 8, 12, 16);

        var error = await TestData.ThrowsAppException(() => SignIn());

        Assert.Equal(AccountErrorCodes.SignInLocked, error.Code);
    }

    [Fact]
    public async Task The_lock_ends_15_minutes_after_the_newest_failure()
    {
        GivenUser(TestData.ConfirmedUser());
        GivenFailuresMinutesAgo(15, 16, 17, 18, 19);

        var result = await SignIn();

        Assert.Equal("ACCESS", result.AccessToken);
    }

    [Fact]
    public async Task Four_failures_do_not_lock()
    {
        GivenUser(TestData.ConfirmedUser());
        GivenFailuresMinutesAgo(1, 2, 3, 4);

        var result = await SignIn();

        Assert.Equal("ACCESS", result.AccessToken);
    }

    [Theory]
    [InlineData("", TestData.Password, nameof(SignInInDto.Email), ValidationRuleCodes.EmailRequired)]
    [InlineData("ali", TestData.Password, nameof(SignInInDto.Email), ValidationRuleCodes.EmailFormat)]
    [InlineData(TestData.Email, "", nameof(SignInInDto.Password), ValidationRuleCodes.PasswordRequired)]
    public async Task Empty_or_malformed_fields_fail_validation_before_any_lookup(string email, string password, string field, string code)
    {
        var error = await Assert.ThrowsAsync<ValidationException>(() => SignIn(email, password));

        Assert.Contains(error.Errors, failure => failure.PropertyName == field && failure.ErrorCode == code);
        await users.DidNotReceiveWithAnyArgs().GetByEmailAsync(default!, default);
    }

    [Fact]
    public async Task A_short_password_is_checked_against_the_account_not_refused_by_the_new_password_rules()
    {
        GivenUser(TestData.ConfirmedUser());

        var error = await TestData.ThrowsAppException(() => SignIn(password: "abc"));

        Assert.Equal(AccountErrorCodes.InvalidCredentials, error.Code);
    }
}

