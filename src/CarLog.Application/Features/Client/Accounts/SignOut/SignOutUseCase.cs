using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Abstractions.Security;
using CarLog.Application.Features.Client.Accounts.SignOut.Dto;
using CarLog.Domain.Enums;
using FluentValidation;

namespace CarLog.Application.Features.Client.Accounts.SignOut;

/// <summary>
/// Default implementation of <see cref="ISignOutUseCase"/>.
/// </summary>
internal sealed class SignOutUseCase(
    IRefreshTokenRepository refreshTokens,
    IUnitOfWork unitOfWork,
    ISecretHasher secretHasher,
    IValidator<SignOutInDto> validator,
    TimeProvider timeProvider) : ISignOutUseCase
{
    /// <inheritdoc />
    public async Task<SignOutOutDto> ExecuteAsync(SignOutInDto input, CancellationToken cancellationToken = default)
    {
        // Validate
        await validator.ValidateAndThrowAsync(input, cancellationToken);

        // Unknown token: nothing to end, and no error (FR-4). No access token is needed, so an expired one
        // never leaves the refresh token alive (Q-13)
        var token = await refreshTokens.GetByHashAsync(secretHasher.Hash(input.RefreshToken), cancellationToken);
        if (token is null)
        {
            return new SignOutOutDto();
        }

        // Revoke the active tokens of this browser's family only
        var now = timeProvider.GetUtcNow().UtcDateTime;
        foreach (var familyToken in await refreshTokens.GetActiveByFamilyAsync(token.FamilyId, cancellationToken))
        {
            familyToken.Revoke(RefreshTokenRevocationReason.SignedOut, now);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new SignOutOutDto();
    }
}
