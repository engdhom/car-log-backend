using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Abstractions.Security;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.Common.SessionIssuer;
using CarLog.Application.Features.Client.Accounts.RefreshSession;
using CarLog.Application.Features.Client.Accounts.RefreshSession.Dto;
using CarLog.Application.Features.Client.Accounts.SignOut;
using CarLog.Application.Features.Client.Accounts.SignOut.Dto;
using CarLog.Application.Tests.Support;
using CarLog.Domain.Entities;
using CarLog.Domain.Enums;
using FluentValidation;
using NSubstitute;

namespace CarLog.Application.Tests.Features.Client.Accounts;

/// <summary>Issuing, rotating and ending sessions (FR-3, FR-4, D-8, D-27, Q-13).</summary>
public sealed class SessionUseCaseTests
{
    private readonly IRefreshTokenRepository refreshTokens = Substitute.For<IRefreshTokenRepository>();
    private readonly IUserRepository users = Substitute.For<IUserRepository>();
    private readonly IUnitOfWork unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly ISecretHasher secretHasher = Substitute.For<ISecretHasher>();
    private readonly ISessionIssuer sessionIssuer = Substitute.For<ISessionIssuer>();
    private readonly FixedTimeProvider timeProvider = new(TestData.Now);
    private readonly User user = TestData.ConfirmedUser();
    private readonly Guid familyId = Guid.NewGuid();
    private readonly Guid newTokenId = Guid.NewGuid();

    public SessionUseCaseTests()
    {
        secretHasher.Hash(Arg.Any<string>()).Returns(call => "HASH:" + call.Arg<string>());
        users.GetByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);
        sessionIssuer.IssueAsync(user.Id, Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns(new IssuedSession(newTokenId, "NEW-ACCESS", TestData.Now.AddHours(1), "NEW-REFRESH", TestData.Now.AddDays(30)));
    }

    private RefreshToken GivenToken(string value, DateTime? expiresAt = null)
    {
        var token = RefreshToken.Create(user.Id, familyId, "HASH:" + value, expiresAt ?? TestData.Now.AddDays(10));
        refreshTokens.GetByHashAsync("HASH:" + value, Arg.Any<CancellationToken>()).Returns(token);

        return token;
    }

    private RefreshSessionUseCase RefreshUseCase() =>
        new(refreshTokens, users, unitOfWork, secretHasher, sessionIssuer, new RefreshSessionValidator(), timeProvider);

    private SignOutUseCase SignOutUseCase() =>
        new(refreshTokens, unitOfWork, secretHasher, new SignOutValidator(), timeProvider);

    // Refresh

    [Fact]
    public async Task Refresh_rotates_the_token_inside_the_same_family()
    {
        var token = GivenToken("OLD");

        var result = await RefreshUseCase().ExecuteAsync(new RefreshSessionInDto("OLD"));

        Assert.Equal("NEW-REFRESH", result.RefreshToken);
        Assert.Equal(RefreshTokenRevocationReason.Rotated, token.RevocationReason);
        Assert.Equal(newTokenId, token.ReplacedByTokenId);
        await sessionIssuer.Received(1).IssueAsync(user.Id, familyId, Arg.Any<CancellationToken>());
        await unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Reusing_a_rotated_token_revokes_the_whole_family_D8()
    {
        var rotated = GivenToken("OLD");
        rotated.Rotate(Guid.NewGuid(), TestData.Now.AddMinutes(-5));
        var current = RefreshToken.Create(user.Id, familyId, "HASH:CURRENT", TestData.Now.AddDays(30));
        refreshTokens.GetActiveByFamilyAsync(familyId, Arg.Any<CancellationToken>()).Returns([current]);

        var error = await TestData.ThrowsAppException(() => RefreshUseCase().ExecuteAsync(new RefreshSessionInDto("OLD")));

        Assert.Equal((AccountErrorCodes.SessionExpired, ErrorKind.Unauthorized), (error.Code, error.Kind));
        Assert.Equal(RefreshTokenRevocationReason.ReuseDetected, current.RevocationReason);
        await unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await sessionIssuer.DidNotReceiveWithAnyArgs().IssueAsync(default, default, default);
    }

    [Fact]
    public async Task An_unknown_token_is_SessionExpired()
    {
        var error = await TestData.ThrowsAppException(() => RefreshUseCase().ExecuteAsync(new RefreshSessionInDto("UNKNOWN")));

        Assert.Equal(AccountErrorCodes.SessionExpired, error.Code);
    }

    [Fact]
    public async Task An_expired_token_is_SessionExpired()
    {
        GivenToken("OLD", expiresAt: TestData.Now);

        var error = await TestData.ThrowsAppException(() => RefreshUseCase().ExecuteAsync(new RefreshSessionInDto("OLD")));

        Assert.Equal(AccountErrorCodes.SessionExpired, error.Code);
    }

    [Theory]
    [InlineData(RefreshTokenRevocationReason.SignedOut)]
    [InlineData(RefreshTokenRevocationReason.PasswordReset)]
    [InlineData(RefreshTokenRevocationReason.ReuseDetected)]
    public async Task A_token_revoked_for_another_reason_is_SessionExpired_without_revoking_the_family(RefreshTokenRevocationReason reason)
    {
        GivenToken("OLD").Revoke(reason, TestData.Now.AddMinutes(-1));

        var error = await TestData.ThrowsAppException(() => RefreshUseCase().ExecuteAsync(new RefreshSessionInDto("OLD")));

        Assert.Equal(AccountErrorCodes.SessionExpired, error.Code);
        await refreshTokens.DidNotReceiveWithAnyArgs().GetActiveByFamilyAsync(default, default);
    }

    [Fact]
    public async Task A_token_of_a_missing_user_is_SessionExpired()
    {
        GivenToken("OLD");
        users.GetByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns((User?)null);

        var error = await TestData.ThrowsAppException(() => RefreshUseCase().ExecuteAsync(new RefreshSessionInDto("OLD")));

        Assert.Equal(AccountErrorCodes.SessionExpired, error.Code);
    }

    [Fact]
    public async Task An_empty_refresh_token_fails_validation()
    {
        var error = await Assert.ThrowsAsync<ValidationException>(() => RefreshUseCase().ExecuteAsync(new RefreshSessionInDto("")));

        Assert.Contains(error.Errors, failure => failure.ErrorCode == ValidationRuleCodes.RefreshTokenRequired);
    }

    // Sign-out

    [Fact]
    public async Task Sign_out_revokes_only_the_active_tokens_of_this_family_FR4()
    {
        GivenToken("THIS");
        var sameFamily = RefreshToken.Create(user.Id, familyId, "HASH:SAME", TestData.Now.AddDays(30));
        refreshTokens.GetActiveByFamilyAsync(familyId, Arg.Any<CancellationToken>()).Returns([sameFamily]);

        await SignOutUseCase().ExecuteAsync(new SignOutInDto("THIS"));

        Assert.Equal(RefreshTokenRevocationReason.SignedOut, sameFamily.RevocationReason);
        await refreshTokens.DidNotReceiveWithAnyArgs().GetActiveByUserAsync(default, default);
        await unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Sign_out_with_an_unknown_token_succeeds_and_changes_nothing()
    {
        await SignOutUseCase().ExecuteAsync(new SignOutInDto("UNKNOWN"));

        await unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }

    [Fact]
    public async Task Sign_out_without_a_token_fails_validation()
    {
        var error = await Assert.ThrowsAsync<ValidationException>(() => SignOutUseCase().ExecuteAsync(new SignOutInDto("")));

        Assert.Contains(error.Errors, failure => failure.ErrorCode == ValidationRuleCodes.RefreshTokenRequired);
    }
}

/// <summary>What a new session holds (D-8).</summary>
public sealed class SessionIssuerTests
{
    [Fact]
    public async Task A_session_stores_only_the_hash_of_a_30_day_refresh_token()
    {
        var refreshTokens = Substitute.For<IRefreshTokenRepository>();
        var accessTokenIssuer = Substitute.For<IAccessTokenIssuer>();
        var secretGenerator = Substitute.For<ISecretGenerator>();
        var secretHasher = Substitute.For<ISecretHasher>();
        var userId = Guid.NewGuid();
        var familyId = Guid.NewGuid();
        secretGenerator.GenerateRefreshToken().Returns("RAW");
        secretHasher.Hash("RAW").Returns("HASH:RAW");
        accessTokenIssuer.Issue(userId).Returns(new Abstractions.Security.AccessToken("JWT", TestData.Now.AddHours(1)));
        var issuer = new SessionIssuer(refreshTokens, accessTokenIssuer, secretGenerator, secretHasher,
            TestData.DefaultAccountOptions(), new FixedTimeProvider(TestData.Now));

        var session = await issuer.IssueAsync(userId, familyId);

        Assert.Equal("RAW", session.RefreshToken);
        Assert.Equal("JWT", session.AccessToken);
        Assert.Equal(TestData.Now.AddDays(30), session.RefreshTokenExpiresAt);
        await refreshTokens.Received(1).AddAsync(
            Arg.Is<RefreshToken>(token => token.TokenHash == "HASH:RAW" && token.FamilyId == familyId
                && token.UserId == userId && token.Id == session.RefreshTokenId),
            Arg.Any<CancellationToken>());
    }
}
