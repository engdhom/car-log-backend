using CarLog.Application.Abstractions.Email;
using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Abstractions.Security;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.Accounts.Common.OneTimeCodeVerifier;
using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Application.Features.Client.Accounts.ResetPassword.Dto;
using CarLog.Domain.Enums;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CarLog.Application.Features.Client.Accounts.ResetPassword;

/// <summary>
/// Default implementation of <see cref="IResetPasswordUseCase"/>.
/// </summary>
internal sealed class ResetPasswordUseCase(
    IUserRepository users,
    IRefreshTokenRepository refreshTokens,
    IFailedSignInAttemptRepository failedSignInAttempts,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    IOneTimeCodeVerifier oneTimeCodeVerifier,
    IEmailSender emailSender,
    IOptions<SupportOptions> supportOptions,
    IValidator<ResetPasswordInDto> validator,
    TimeProvider timeProvider,
    ILogger<ResetPasswordUseCase> logger) : IResetPasswordUseCase
{
    /// <inheritdoc />
    public async Task<ResetPasswordOutDto> ExecuteAsync(ResetPasswordInDto input, CancellationToken cancellationToken = default)
    {
        // Clean the input, then validate
        var normalized = input with
        {
            Email = InputNormalizer.NormalizeEmail(input.Email),
            Code = InputNormalizer.NormalizeCode(input.Code),
            NewPassword = InputNormalizer.NormalizePassword(input.NewPassword),
            ConfirmNewPassword = InputNormalizer.NormalizePassword(input.ConfirmNewPassword)
        };
        await validator.ValidateAndThrowAsync(normalized, cancellationToken);

        // No account means no code to check
        var user = await users.GetByEmailAsync(normalized.Email, cancellationToken)
            ?? throw new AppException(AccountErrorCodes.CodeExpired, ErrorKind.InvalidRequest);

        // Check the reset code; a wrong code throws
        await oneTimeCodeVerifier.VerifyAsync(user, OneTimeCodePurpose.PasswordReset, normalized.Code, cancellationToken);

        // New password; the code proves the email, so it is confirmed too (D-21)
        var now = timeProvider.GetUtcNow().UtcDateTime;
        user.ResetPassword(passwordHasher.Hash(normalized.NewPassword), now);

        // End every session on every device (D-20)
        foreach (var refreshToken in await refreshTokens.GetActiveByUserAsync(user.Id, cancellationToken))
        {
            refreshToken.Revoke(RefreshTokenRevocationReason.PasswordReset, now);
        }

        // Clear the sign-in lock (FR-7)
        foreach (var attempt in await failedSignInAttempts.GetUnclearedAsync(user.Email, cancellationToken))
        {
            attempt.Clear(now);
        }

        // One save for the code, the password, the sessions and the lock
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // Notify the owner (D-22); a failed notice does not undo the change
        try
        {
            await emailSender.SendAsync(
                user.Email,
                AccountEmails.PasswordChangedSubject,
                AccountEmails.PasswordChangedBody(supportOptions.Value.Email),
                cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogWarning(exception, "Could not send the password change notice for user {UserId}", user.Id);
        }

        return new ResetPasswordOutDto();
    }
}
