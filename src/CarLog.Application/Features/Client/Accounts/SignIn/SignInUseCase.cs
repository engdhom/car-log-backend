using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Abstractions.Security;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.Accounts.Common.OneTimeCodeSender;
using CarLog.Application.Features.Client.Accounts.Common.SessionIssuer;
using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.SignIn.Dto;
using CarLog.Domain.Entities;
using CarLog.Domain.Enums;
using FluentValidation;
using Microsoft.Extensions.Options;

namespace CarLog.Application.Features.Client.Accounts.SignIn;

/// <summary>
/// Default implementation of <see cref="ISignInUseCase"/>.
/// </summary>
internal sealed class SignInUseCase(
    IUserRepository users,
    IFailedSignInAttemptRepository failedSignInAttempts,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    IOneTimeCodeSender oneTimeCodeSender,
    ISessionIssuer sessionIssuer,
    IValidator<SignInInDto> validator,
    IOptions<AccountOptions> accountOptions,
    TimeProvider timeProvider) : ISignInUseCase
{
    /// <inheritdoc />
    public async Task<SignInOutDto> ExecuteAsync(SignInInDto input, CancellationToken cancellationToken = default)
    {
        // Clean the input, then validate
        var normalized = input with
        {
            Email = InputNormalizer.NormalizeEmail(input.Email),
            Password = InputNormalizer.NormalizePassword(input.Password)
        };
        await validator.ValidateAndThrowAsync(normalized, cancellationToken);
        var now = timeProvider.GetUtcNow().UtcDateTime;

        // Locked emails are refused even with the right password, and the attempt is not recorded (D-7)
        await ThrowIfLockedAsync(normalized.Email, now, cancellationToken);

        // Too long to be right, so it is not hashed (D-42); unknown email or wrong password look the same
        var user = await users.GetByEmailAsync(normalized.Email, cancellationToken);
        var isTooLong = normalized.Password.EnumerateRunes().Count() > AccountRules.MaxPasswordLength;
        if (user is null || isTooLong || !passwordHasher.Verify(user.PasswordHash, normalized.Password))
        {
            await failedSignInAttempts.AddAsync(FailedSignInAttempt.Record(normalized.Email), cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            throw new AppException(AccountErrorCodes.InvalidCredentials, ErrorKind.Unauthorized);
        }

        // Right credentials but unconfirmed: send a code and open the confirmation page (D-6, D-34)
        if (!user.IsEmailConfirmed)
        {
            var codeResult = await oneTimeCodeSender.IssueAsync(user, OneTimeCodePurpose.EmailConfirmation, cancellationToken);

            throw new AppException(
                AccountErrorCodes.EmailNotConfirmed,
                ErrorKind.Forbidden,
                new Dictionary<string, object>
                {
                    ["codeDeliveryStatus"] = codeResult.Status.ToString(),
                    ["resendAvailableInSeconds"] = codeResult.ResendAvailableInSeconds
                });
        }

        // Success clears the failed attempts (D-26)
        foreach (var attempt in await failedSignInAttempts.GetUnclearedAsync(normalized.Email, cancellationToken))
        {
            attempt.Clear(now);
        }

        // A new session family for this browser
        var session = await sessionIssuer.IssueAsync(user.Id, Guid.NewGuid(), cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new SignInOutDto(session.AccessToken, session.AccessTokenExpiresAt, session.RefreshToken, session.RefreshTokenExpiresAt);
    }

    /// <summary>
    /// Locked when the newest 5 uncleared failures fit in 15 minutes and the newest is under 15 minutes old;
    /// the lock ends 15 minutes after the newest failure (D-7, not a moving window).
    /// </summary>
    private async Task ThrowIfLockedAsync(string email, DateTime now, CancellationToken cancellationToken)
    {
        var latestTimes = await failedSignInAttempts.GetLatestUnclearedTimesAsync(email, AccountRules.MaxFailedSignIns, cancellationToken);
        if (latestTimes.Count < AccountRules.MaxFailedSignIns)
        {
            return;
        }

        // Newest first, so the first is the newest and the last is the oldest of the five
        var newest = latestTimes[0];
        var oldest = latestTimes[^1];
        var lockWindow = accountOptions.Value.SignInLockWindow;
        var lockEndsAt = newest + lockWindow;
        if (newest - oldest <= lockWindow && now < lockEndsAt)
        {
            throw new AppException(
                AccountErrorCodes.SignInLocked,
                ErrorKind.TooManyRequests,
                new Dictionary<string, object> { ["retryAfterMinutes"] = (int)Math.Ceiling((lockEndsAt - now).TotalMinutes) });
        }
    }
}
