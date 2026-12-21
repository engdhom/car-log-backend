using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Abstractions.Security;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Domain.Entities;
using CarLog.Domain.Enums;

namespace CarLog.Application.Features.Client.Accounts.Common.OneTimeCodeVerifier;

/// <summary>
/// Default implementation of <see cref="IOneTimeCodeVerifier"/>.
/// </summary>
internal sealed class OneTimeCodeVerifier(
    IOneTimeCodeRepository oneTimeCodes,
    IUnitOfWork unitOfWork,
    ISecretHasher secretHasher,
    TimeProvider timeProvider) : IOneTimeCodeVerifier
{
    /// <inheritdoc />
    public async Task VerifyAsync(User user, OneTimeCodePurpose purpose, string code, CancellationToken cancellationToken = default)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;

        // Only the newest code can be valid: a newer code always cancels the older one
        var latest = await oneTimeCodes.GetLatestAsync(user.Id, purpose, cancellationToken);

        // Cancelled by too many attempts
        if (latest?.RevocationReason == OneTimeCodeRevocationReason.TooManyAttempts)
        {
            throw new AppException(AccountErrorCodes.CodeAttemptsExceeded, ErrorKind.InvalidRequest);
        }

        // No code, already used, or past its validity: a new code is needed
        if (latest is null || latest.ConsumedAt is not null || latest.RevokedAt is not null || latest.IsExpired(now))
        {
            throw new AppException(AccountErrorCodes.CodeExpired, ErrorKind.InvalidRequest);
        }

        // Wrong code: count it, save, and report what is left
        if (!secretHasher.Matches(latest.CodeHash, code))
        {
            latest.RecordFailedAttempt(now);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            if (latest.RevokedAt is not null)
            {
                throw new AppException(AccountErrorCodes.CodeAttemptsExceeded, ErrorKind.InvalidRequest);
            }

            throw new AppException(
                AccountErrorCodes.CodeIncorrect,
                ErrorKind.InvalidRequest,
                new Dictionary<string, object> { ["attemptsLeft"] = latest.AttemptsLeft });
        }

        // Correct code: it cannot be used again
        latest.Consume(now);
    }
}
