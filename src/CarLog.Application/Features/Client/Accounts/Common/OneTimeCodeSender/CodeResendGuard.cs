using CarLog.Application.Common.Enums;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.Accounts.Common;

namespace CarLog.Application.Features.Client.Accounts.Common.OneTimeCodeSender;

/// <summary>
/// Turns a refused "Resend" into the 429 errors of FR-2 and FR-7.
/// </summary>
internal static class CodeResendGuard
{
    /// <summary>Throws ResendCooldown or HourlyCodeLimit when no new code was created.</summary>
    public static void ThrowIfRefused(CodeIssueResult result)
    {
        switch (result.Status)
        {
            // Asked again within 120 seconds
            case CodeDeliveryStatus.PreviousCodeStillValid:
                throw new AppException(
                    AccountErrorCodes.ResendCooldown,
                    ErrorKind.TooManyRequests,
                    new Dictionary<string, object> { ["retryAfterSeconds"] = result.ResendAvailableInSeconds });

            // More than 5 codes in the hour; shown in whole minutes, rounded up
            case CodeDeliveryStatus.HourlyLimitReached:
                throw new AppException(
                    AccountErrorCodes.HourlyCodeLimit,
                    ErrorKind.TooManyRequests,
                    new Dictionary<string, object> { ["retryAfterMinutes"] = (int)Math.Ceiling(result.ResendAvailableInSeconds / 60d) });
        }
    }
}
