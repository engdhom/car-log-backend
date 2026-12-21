using CarLog.Domain.Entities;
using CarLog.Domain.Enums;

namespace CarLog.Application.Features.Client.Accounts.Common.OneTimeCodeSender;

/// <summary>
/// Issues and emails one-time codes within the cooldown and hourly limits (D-1, D-25, D-34).
/// </summary>
internal interface IOneTimeCodeSender
{
    /// <summary>
    /// Creates a new code for the user and purpose and emails it, unless the cooldown or the hourly limit
    /// stops it. A new code cancels the previous active one. Saves its own changes.
    /// </summary>
    Task<CodeIssueResult> IssueAsync(User user, OneTimeCodePurpose purpose, CancellationToken cancellationToken = default);
}
