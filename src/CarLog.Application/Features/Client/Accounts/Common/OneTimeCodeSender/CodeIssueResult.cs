using CarLog.Application.Common.Enums;

namespace CarLog.Application.Features.Client.Accounts.Common.OneTimeCodeSender;

/// <summary>
/// Outcome of a request for a new one-time code.
/// </summary>
/// <param name="Status">What happened to the code.</param>
/// <param name="ResendAvailableInSeconds">Seconds until a new code can be requested.</param>
internal sealed record CodeIssueResult(CodeDeliveryStatus Status, int ResendAvailableInSeconds);
