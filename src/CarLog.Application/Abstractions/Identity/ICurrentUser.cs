namespace CarLog.Application.Abstractions.Identity;

/// <summary>
/// The signed-in user of the current request, if any.
/// </summary>
public interface ICurrentUser
{
    /// <summary>The user id from the access token, or null for anonymous requests.</summary>
    Guid? UserId { get; }
}
