using CarLog.Application.Abstractions.Email;
using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Abstractions.Security;
using CarLog.Application.Common.Enums;
using CarLog.Application.Features.Client.Accounts.Common;
using CarLog.Domain.Entities;
using CarLog.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace CarLog.Application.Features.Client.Accounts.Common.OneTimeCodeSender;

/// <summary>
/// Default implementation of <see cref="IOneTimeCodeSender"/>.
/// </summary>
internal sealed class OneTimeCodeSender(
    IOneTimeCodeRepository oneTimeCodes,
    IUnitOfWork unitOfWork,
    ISecretGenerator secretGenerator,
    ISecretHasher secretHasher,
    IEmailSender emailSender,
    TimeProvider timeProvider,
    ILogger<OneTimeCodeSender> logger) : IOneTimeCodeSender
{
    /// <inheritdoc />
    public async Task<CodeIssueResult> IssueAsync(User user, OneTimeCodePurpose purpose, CancellationToken cancellationToken = default)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;

        // Cooldown: the newest code, sent or not, blocks a new one for 120 seconds (D-1, D-25)
        var latest = await oneTimeCodes.GetLatestAsync(user.Id, purpose, cancellationToken);
        if (latest is not null && now - latest.CreatedAt < AccountRules.CodeResendCooldown)
        {
            return new CodeIssueResult(
                CodeDeliveryStatus.PreviousCodeStillValid,
                SecondsUntil(latest.CreatedAt + AccountRules.CodeResendCooldown, now));
        }

        // Hourly limit: at most 5 codes in the last hour, from every source (D-34)
        var recentTimes = await oneTimeCodes.GetCreatedTimesSinceAsync(user.Id, purpose, now - AccountRules.CodeLimitWindow, cancellationToken);
        if (recentTimes.Count >= AccountRules.MaxCodesPerWindow)
        {
            return new CodeIssueResult(
                CodeDeliveryStatus.HourlyLimitReached,
                SecondsUntil(recentTimes[0] + AccountRules.CodeLimitWindow, now));
        }

        // Cancel the previous active code first, so the one-active-code index is never broken
        if (latest is { ConsumedAt: null, RevokedAt: null })
        {
            latest.Revoke(OneTimeCodeRevocationReason.ReplacedByNewCode, now);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        // Create the new code; only its hash is stored
        var code = secretGenerator.GenerateOneTimeCode();
        var oneTimeCode = OneTimeCode.Issue(user.Id, purpose, secretHasher.Hash(code), now + AccountRules.CodeLifetime);
        await oneTimeCodes.AddAsync(oneTimeCode, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // Send the email; a failure keeps the code and is reported, not thrown (FR-1)
        var cooldownSeconds = (int)AccountRules.CodeResendCooldown.TotalSeconds;
        try
        {
            await emailSender.SendAsync(user.Email, AccountEmails.CodeSubject(purpose), AccountEmails.CodeBody(purpose, code), cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogWarning(exception, "Could not send the {Purpose} code email for user {UserId}", purpose, user.Id);

            return new CodeIssueResult(CodeDeliveryStatus.SendFailed, cooldownSeconds);
        }

        // Record the successful send
        oneTimeCode.MarkSent(timeProvider.GetUtcNow().UtcDateTime);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new CodeIssueResult(CodeDeliveryStatus.Sent, cooldownSeconds);
    }

    /// <summary>Whole seconds from now until the moment, rounded up and never negative.</summary>
    private static int SecondsUntil(DateTime moment, DateTime now) =>
        Math.Max(0, (int)Math.Ceiling((moment - now).TotalSeconds));
}
