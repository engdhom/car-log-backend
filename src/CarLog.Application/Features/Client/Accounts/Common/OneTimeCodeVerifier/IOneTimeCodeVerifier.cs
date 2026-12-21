using CarLog.Domain.Entities;
using CarLog.Domain.Enums;

namespace CarLog.Application.Features.Client.Accounts.Common.OneTimeCodeVerifier;

/// <summary>
/// Checks an entered one-time code against the user's newest code for a purpose (FR-2, FR-7).
/// </summary>
internal interface IOneTimeCodeVerifier
{
    /// <summary>
    /// Marks the code as used when it matches (the caller saves). Otherwise throws CodeIncorrect,
    /// CodeAttemptsExceeded or CodeExpired; a wrong attempt is saved before throwing.
    /// </summary>
    Task VerifyAsync(User user, OneTimeCodePurpose purpose, string code, CancellationToken cancellationToken = default);
}
