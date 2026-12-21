namespace CarLog.Application.Abstractions.Security;

/// <summary>
/// Issues the short-lived access tokens that protected endpoints accept.
/// </summary>
public interface IAccessTokenIssuer
{
    /// <summary>Issues an access token for the user.</summary>
    AccessToken Issue(Guid userId);
}
