using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Abstractions.Security;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.Common.OneTimeCodeVerifier;
using CarLog.Application.Tests.Support;
using CarLog.Domain.Entities;
using CarLog.Domain.Enums;
using NSubstitute;

namespace CarLog.Application.Tests.Features.Client.Accounts;

/// <summary>Checking a one-time code: expiry, five attempts and single use (FR-2, FR-7).</summary>
public sealed class OneTimeCodeVerifierTests
{
    private const string RightCode = "48213907";

    private readonly IOneTimeCodeRepository oneTimeCodes = Substitute.For<IOneTimeCodeRepository>();
    private readonly IUnitOfWork unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly ISecretHasher secretHasher = Substitute.For<ISecretHasher>();
    private readonly FixedTimeProvider timeProvider = new(TestData.Now);
    private readonly User user = TestData.UnconfirmedUser();
    private readonly OneTimeCodeVerifier verifier;

    public OneTimeCodeVerifierTests()
    {
        secretHasher.Matches("HASH", RightCode).Returns(true);
        verifier = new OneTimeCodeVerifier(oneTimeCodes, unitOfWork, secretHasher, timeProvider);
    }

    private OneTimeCode GivenLatestCode(DateTime? expiresAt = null)
    {
        var code = OneTimeCode.Issue(user.Id, OneTimeCodePurpose.EmailConfirmation, "HASH", expiresAt ?? TestData.Now.AddMinutes(5));
        oneTimeCodes.GetLatestAsync(user.Id, OneTimeCodePurpose.EmailConfirmation, Arg.Any<CancellationToken>()).Returns(code);

        return code;
    }

    private Task Verify(string code) => verifier.VerifyAsync(user, OneTimeCodePurpose.EmailConfirmation, code);

    [Fact]
    public async Task The_right_code_is_consumed_and_left_for_the_caller_to_save()
    {
        var code = GivenLatestCode();

        await Verify(RightCode);

        Assert.Equal(TestData.Now, code.ConsumedAt);
        await unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }

    [Fact]
    public async Task A_wrong_code_is_saved_and_reports_the_attempts_left()
    {
        var code = GivenLatestCode();

        var error = await TestData.ThrowsAppException(() => Verify("11111111"));

        Assert.Equal(AccountErrorCodes.CodeIncorrect, error.Code);
        Assert.Equal(ErrorKind.InvalidRequest, error.Kind);
        Assert.Equal(4, error.Details["attemptsLeft"]);
        Assert.Equal(1, code.FailedAttemptCount);
        await unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task The_fifth_wrong_code_reports_attempts_exceeded_and_the_right_code_then_fails_too()
    {
        GivenLatestCode();
        for (var attempt = 0; attempt < 4; attempt++)
        {
            await TestData.ThrowsAppException(() => Verify("11111111"));
        }

        var fifth = await TestData.ThrowsAppException(() => Verify("11111111"));
        var afterwards = await TestData.ThrowsAppException(() => Verify(RightCode));

        Assert.Equal(AccountErrorCodes.CodeAttemptsExceeded, fifth.Code);
        Assert.Equal(AccountErrorCodes.CodeAttemptsExceeded, afterwards.Code);
    }

    [Fact]
    public async Task No_code_means_a_new_one_is_needed()
    {
        var error = await TestData.ThrowsAppException(() => Verify(RightCode));

        Assert.Equal(AccountErrorCodes.CodeExpired, error.Code);
    }

    [Fact]
    public async Task An_expired_code_is_refused_even_when_right()
    {
        GivenLatestCode(expiresAt: TestData.Now);

        var error = await TestData.ThrowsAppException(() => Verify(RightCode));

        Assert.Equal(AccountErrorCodes.CodeExpired, error.Code);
    }

    [Fact]
    public async Task A_used_code_cannot_be_used_again()
    {
        GivenLatestCode().Consume(TestData.Now.AddMinutes(-1));

        var error = await TestData.ThrowsAppException(() => Verify(RightCode));

        Assert.Equal(AccountErrorCodes.CodeExpired, error.Code);
    }

    [Fact]
    public async Task A_replaced_code_is_refused_as_expired()
    {
        GivenLatestCode().Revoke(OneTimeCodeRevocationReason.ReplacedByNewCode, TestData.Now.AddMinutes(-1));

        var error = await TestData.ThrowsAppException(() => Verify(RightCode));

        Assert.Equal(AccountErrorCodes.CodeExpired, error.Code);
    }
}
