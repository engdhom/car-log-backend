using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Abstractions.Security;
using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Domain.Entities;
using Microsoft.Extensions.Options;

namespace CarLog.Application.Features.Client.Accounts.Common.SessionIssuer;

/// <summary>
/// Default implementation of <see cref="ISessionIssuer"/>.
/// </summary>
internal sealed class SessionIssuer(
    IRefreshTokenRepository refreshTokens,
    IAccessTokenIssuer accessTokenIssuer,
    ISecretGenerator secretGenerator,
    ISecretHasher secretHasher,
    IOptions<AccountOptions> accountOptions,
    TimeProvider timeProvider) : ISessionIssuer
{
    /// <inheritdoc />
    public async Task<IssuedSession> IssueAsync(Guid userId, Guid familyId, CancellationToken cancellationToken = default)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;

        // Refresh token: random value returned once, only its hash stored
        var refreshTokenValue = secretGenerator.GenerateRefreshToken();
        var refreshTokenExpiresAt = now + accountOptions.Value.RefreshTokenLifetime;
        var refreshToken = RefreshToken.Create(userId, familyId, secretHasher.Hash(refreshTokenValue), refreshTokenExpiresAt);
        await refreshTokens.AddAsync(refreshToken, cancellationToken);

        // Access token: signed, 60 minutes
        var accessToken = accessTokenIssuer.Issue(userId);

        return new IssuedSession(refreshToken.Id, accessToken.Value, accessToken.ExpiresAt, refreshTokenValue, refreshTokenExpiresAt);
    }
}
