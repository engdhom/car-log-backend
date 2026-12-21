namespace CarLog.Application.Features.Client.Accounts.Common.SessionIssuer;

/// <summary>
/// Creates the access token and stages the refresh token of a session (D-8).
/// </summary>
internal interface ISessionIssuer
{
    /// <summary>Stages a refresh token in the family and returns the new pair; the caller saves.</summary>
    Task<IssuedSession> IssueAsync(Guid userId, Guid familyId, CancellationToken cancellationToken = default);
}
