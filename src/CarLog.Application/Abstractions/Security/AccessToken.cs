namespace CarLog.Application.Abstractions.Security;

/// <summary>
/// A signed access token and the moment it stops being accepted.
/// </summary>
/// <param name="Value">The token sent in the Authorization header.</param>
/// <param name="ExpiresAt">The expiry time in UTC.</param>
public sealed record AccessToken(string Value, DateTime ExpiresAt);
