using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Abstractions.Security;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.Accounts.Common.SessionIssuer;
using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.RefreshSession.Dto;
using CarLog.Domain.Enums;
using FluentValidation;

namespace CarLog.Application.Features.Client.Accounts.RefreshSession;

/// <summary>
/// Default implementation of <see cref="IRefreshSessionUseCase"/>.
/// </summary>
internal sealed class RefreshSessionUseCase(
    IRefreshTokenRepository refreshTokens,
    IUserRepository users,
    IUnitOfWork unitOfWork,
    ISecretHasher secretHasher,
    ISessionIssuer sessionIssuer,
    IValidator<RefreshSessionInDto> validator,
    TimeProvider timeProvider) : IRefreshSessionUseCase
{
    /// <inheritdoc />
    public async Task<RefreshSessionOutDto> ExecuteAsync(RefreshSessionInDto input, CancellationToken cancellationToken = default)
    {
        // Validate
        await validator.ValidateAndThrowAsync(input, cancellationToken);
        var now = timeProvider.GetUtcNow().UtcDateTime;

        // Unknown token
        var token = await refreshTokens.GetByHashAsync(secretHasher.Hash(input.RefreshToken), cancellationToken)
            ?? throw SessionExpired();

        // A rotated token used again may be stolen: end its whole family
        if (token.RevocationReason == RefreshTokenRevocationReason.Rotated)
        {
            foreach (var familyToken in await refreshTokens.GetActiveByFamilyAsync(token.FamilyId, cancellationToken))
            {
                familyToken.Revoke(RefreshTokenRevocationReason.ReuseDetected, now);
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);

            throw SessionExpired();
        }

        // Revoked for another reason, or expired
        if (!token.IsActive(now))
        {
            throw SessionExpired();
        }

        // The owner must still exist and be confirmed
        var user = await users.GetByIdAsync(token.UserId, cancellationToken);
        if (user is not { IsEmailConfirmed: true })
        {
            throw SessionExpired();
        }

        // New pair in the same family; the old token points to its replacement
        var session = await sessionIssuer.IssueAsync(user.Id, token.FamilyId, cancellationToken);
        token.Rotate(session.RefreshTokenId, now);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new RefreshSessionOutDto(session.AccessToken, session.AccessTokenExpiresAt, session.RefreshToken, session.RefreshTokenExpiresAt);
    }

    /// <summary>The error every invalid refresh gets.</summary>
    private static AppException SessionExpired() => new(AccountErrorCodes.SessionExpired, ErrorKind.Unauthorized);
}
