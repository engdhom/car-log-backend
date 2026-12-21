using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Abstractions.Security;
using CarLog.Application.Common.Enums;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.Common.OneTimeCodeSender;
using CarLog.Application.Features.Client.Accounts.Common.OneTimeCodeVerifier;
using CarLog.Application.Features.Client.Accounts.ConfirmEmail;
using CarLog.Application.Features.Client.Accounts.ConfirmEmail.Dto;
using CarLog.Application.Features.Client.Accounts.Register;
using CarLog.Application.Features.Client.Accounts.Register.Dto;
using CarLog.Application.Features.Client.Accounts.ResendEmailConfirmation;
using CarLog.Application.Features.Client.Accounts.ResendEmailConfirmation.Dto;
using CarLog.Application.Tests.Support;
using CarLog.Domain.Entities;
using CarLog.Domain.Enums;
using FluentValidation;
using NSubstitute;

namespace CarLog.Application.Tests.Features.Client.Accounts;

/// <summary>Registration, email confirmation and resending the confirmation code (FR-1, FR-2, D-4, D-23, D-30, D-31).</summary>
public sealed class RegistrationUseCaseTests
{
    private readonly IUserRepository users = Substitute.For<IUserRepository>();
    private readonly ILegalDocumentRepository legalDocuments = Substitute.For<ILegalDocumentRepository>();
    private readonly ILegalDocumentAcceptanceRepository legalDocumentAcceptances = Substitute.For<ILegalDocumentAcceptanceRepository>();
    private readonly IUnitOfWork unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IPasswordHasher passwordHasher = Substitute.For<IPasswordHasher>();
    private readonly IOneTimeCodeSender oneTimeCodeSender = Substitute.For<IOneTimeCodeSender>();
    private readonly IOneTimeCodeVerifier oneTimeCodeVerifier = Substitute.For<IOneTimeCodeVerifier>();
    private readonly FixedTimeProvider timeProvider = new(TestData.Now);
    private readonly LegalDocument terms = EntityFactory.Create<LegalDocument>().With(nameof(LegalDocument.Kind), LegalDocumentKind.Terms);
    private readonly LegalDocument privacy = EntityFactory.Create<LegalDocument>().With(nameof(LegalDocument.Kind), LegalDocumentKind.Privacy);

    public RegistrationUseCaseTests()
    {
        passwordHasher.Hash(Arg.Any<string>()).Returns(call => "HASHED:" + call.Arg<string>());
        legalDocuments.GetCurrentAsync(LegalDocumentKind.Terms, TestData.Now, Arg.Any<CancellationToken>()).Returns(terms);
        legalDocuments.GetCurrentAsync(LegalDocumentKind.Privacy, TestData.Now, Arg.Any<CancellationToken>()).Returns(privacy);
        oneTimeCodeSender.IssueAsync(Arg.Any<User>(), OneTimeCodePurpose.EmailConfirmation, Arg.Any<CancellationToken>())
            .Returns(new CodeIssueResult(CodeDeliveryStatus.Sent, 120));
    }

    private RegisterUseCase RegisterUseCase() =>
        new(users, legalDocuments, legalDocumentAcceptances, unitOfWork, passwordHasher, oneTimeCodeSender, new RegisterValidator(), timeProvider);

    private static RegisterInDto RegisterInput(string email = " ALI@carlog.test ", string fullName = "علـــي  أحمد") =>
        new(fullName, email, TestData.Password, TestData.Password, true);

    private User GivenUser(User user)
    {
        users.GetByEmailAsync(TestData.Email, Arg.Any<CancellationToken>()).Returns(user);

        return user;
    }

    // Register

    [Fact]
    public async Task A_new_email_creates_an_unconfirmed_user_records_both_consents_and_sends_a_code()
    {
        var result = await RegisterUseCase().ExecuteAsync(RegisterInput());

        Assert.Equal(new RegisterOutDto(TestData.Email, CodeDeliveryStatus.Sent, 120), result);
        await users.Received(1).AddAsync(
            Arg.Is<User>(user => user.Email == TestData.Email && user.FullName == "علي أحمد"
                && user.PasswordHash == "HASHED:" + TestData.Password && !user.IsEmailConfirmed),
            Arg.Any<CancellationToken>());
        await legalDocumentAcceptances.Received(2).AddAsync(Arg.Any<LegalDocumentAcceptance>(), Arg.Any<CancellationToken>());
        await oneTimeCodeSender.Received(1).IssueAsync(Arg.Is<User>(user => user.Email == TestData.Email),
            OneTimeCodePurpose.EmailConfirmation, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_confirmed_email_is_refused_with_409_and_nothing_is_saved()
    {
        GivenUser(TestData.ConfirmedUser());

        var error = await TestData.ThrowsAppException(() => RegisterUseCase().ExecuteAsync(RegisterInput()));

        Assert.Equal((AccountErrorCodes.EmailAlreadyRegistered, ErrorKind.Conflict), (error.Code, error.Kind));
        await unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
        await oneTimeCodeSender.DidNotReceiveWithAnyArgs().IssueAsync(default!, default, default);
    }

    [Fact]
    public async Task An_unconfirmed_email_keeps_the_same_user_with_the_new_name_and_password_D30_D31()
    {
        var existing = GivenUser(TestData.UnconfirmedUser());
        oneTimeCodeSender.IssueAsync(existing, OneTimeCodePurpose.EmailConfirmation, Arg.Any<CancellationToken>())
            .Returns(new CodeIssueResult(CodeDeliveryStatus.PreviousCodeStillValid, 80));

        var result = await RegisterUseCase().ExecuteAsync(RegisterInput(fullName: "Second Name"));

        Assert.Equal("Second Name", existing.FullName);
        Assert.Equal("HASHED:" + TestData.Password, existing.PasswordHash);
        Assert.Equal(CodeDeliveryStatus.PreviousCodeStillValid, result.CodeDeliveryStatus);
        Assert.Equal(80, result.ResendAvailableInSeconds);
        await users.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task Invalid_input_is_refused_before_any_lookup()
    {
        var input = RegisterInput() with { HasAcceptedLegalDocuments = false };

        await Assert.ThrowsAsync<ValidationException>(() => RegisterUseCase().ExecuteAsync(input));

        await users.DidNotReceiveWithAnyArgs().GetByEmailAsync(default!, default);
    }

    [Fact]
    public async Task The_password_is_hashed_after_NFC_normalisation_D41()
    {
        const string decomposed = "\u0627\u0654bc12345";
        var input = RegisterInput() with { Password = decomposed, ConfirmPassword = decomposed };

        await RegisterUseCase().ExecuteAsync(input);

        passwordHasher.Received(1).Hash("\u0623bc12345");
    }

    // Confirm

    private ConfirmEmailUseCase ConfirmUseCase() =>
        new(users, unitOfWork, oneTimeCodeVerifier, new ConfirmEmailValidator(), timeProvider);

    [Fact]
    public async Task A_right_code_confirms_the_email_and_saves_once()
    {
        var user = GivenUser(TestData.UnconfirmedUser());

        await ConfirmUseCase().ExecuteAsync(new ConfirmEmailInDto(TestData.Email, " ٤٨٢١ ٣٩٠٧ "));

        Assert.Equal(TestData.Now, user.EmailConfirmedAt);
        await oneTimeCodeVerifier.Received(1).VerifyAsync(user, OneTimeCodePurpose.EmailConfirmation, "48213907", Arg.Any<CancellationToken>());
        await unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_wrong_code_leaves_the_email_unconfirmed()
    {
        var user = GivenUser(TestData.UnconfirmedUser());
        oneTimeCodeVerifier.VerifyAsync(default!, default, default!, default)
            .ReturnsForAnyArgs(Task.FromException(new AppException(AccountErrorCodes.CodeIncorrect, ErrorKind.InvalidRequest)));

        await TestData.ThrowsAppException(() => ConfirmUseCase().ExecuteAsync(new ConfirmEmailInDto(TestData.Email, "11111111")));

        Assert.False(user.IsEmailConfirmed);
    }

    [Fact]
    public async Task An_unknown_email_is_answered_as_an_expired_code()
    {
        var error = await TestData.ThrowsAppException(() => ConfirmUseCase().ExecuteAsync(new ConfirmEmailInDto(TestData.Email, "48213907")));

        Assert.Equal(AccountErrorCodes.CodeExpired, error.Code);
    }

    [Fact]
    public async Task An_already_confirmed_email_is_409_and_the_code_is_not_checked()
    {
        GivenUser(TestData.ConfirmedUser());

        var error = await TestData.ThrowsAppException(() => ConfirmUseCase().ExecuteAsync(new ConfirmEmailInDto(TestData.Email, "48213907")));

        Assert.Equal((AccountErrorCodes.EmailAlreadyConfirmed, ErrorKind.Conflict), (error.Code, error.Kind));
        await oneTimeCodeVerifier.DidNotReceiveWithAnyArgs().VerifyAsync(default!, default, default!, default);
    }

    [Theory]
    [InlineData("1234567", ValidationRuleCodes.CodeFormat)]
    [InlineData("123456789", ValidationRuleCodes.CodeFormat)]
    [InlineData("1234abcd", ValidationRuleCodes.CodeFormat)]
    [InlineData("", ValidationRuleCodes.CodeRequired)]
    public async Task A_code_that_is_not_8_digits_fails_validation(string code, string expectedRule)
    {
        var error = await Assert.ThrowsAsync<ValidationException>(() => ConfirmUseCase().ExecuteAsync(new ConfirmEmailInDto(TestData.Email, code)));

        Assert.Contains(error.Errors, failure => failure.ErrorCode == expectedRule);
    }

    // Resend confirmation

    private ResendEmailConfirmationUseCase ResendUseCase() =>
        new(users, oneTimeCodeSender, new ResendEmailConfirmationValidator(), TestData.DefaultAccountOptions());

    [Fact]
    public async Task Resend_for_an_unknown_email_looks_like_a_first_send_and_sends_nothing_D70()
    {
        var result = await ResendUseCase().ExecuteAsync(new ResendEmailConfirmationInDto(TestData.Email));

        Assert.Equal(new ResendEmailConfirmationOutDto(CodeDeliveryStatus.Sent, 120), result);
        await oneTimeCodeSender.DidNotReceiveWithAnyArgs().IssueAsync(default!, default, default);
    }

    [Fact]
    public async Task Resend_inside_the_cooldown_is_429_for_a_registered_email()
    {
        var user = GivenUser(TestData.UnconfirmedUser());
        oneTimeCodeSender.IssueAsync(user, OneTimeCodePurpose.EmailConfirmation, Arg.Any<CancellationToken>())
            .Returns(new CodeIssueResult(CodeDeliveryStatus.PreviousCodeStillValid, 45));

        var error = await TestData.ThrowsAppException(() => ResendUseCase().ExecuteAsync(new ResendEmailConfirmationInDto(TestData.Email)));

        Assert.Equal((AccountErrorCodes.ResendCooldown, ErrorKind.TooManyRequests), (error.Code, error.Kind));
        Assert.Equal(45, error.Details["retryAfterSeconds"]);
    }

    [Fact]
    public async Task Resend_reports_a_failed_send_without_throwing()
    {
        var user = GivenUser(TestData.UnconfirmedUser());
        oneTimeCodeSender.IssueAsync(user, OneTimeCodePurpose.EmailConfirmation, Arg.Any<CancellationToken>())
            .Returns(new CodeIssueResult(CodeDeliveryStatus.SendFailed, 120));

        var result = await ResendUseCase().ExecuteAsync(new ResendEmailConfirmationInDto(TestData.Email));

        Assert.Equal(CodeDeliveryStatus.SendFailed, result.CodeDeliveryStatus);
    }

    [Fact]
    public async Task Resend_for_a_confirmed_email_is_409()
    {
        GivenUser(TestData.ConfirmedUser());

        var error = await TestData.ThrowsAppException(() => ResendUseCase().ExecuteAsync(new ResendEmailConfirmationInDto(TestData.Email)));

        Assert.Equal(AccountErrorCodes.EmailAlreadyConfirmed, error.Code);
    }
}
