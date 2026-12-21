using CarLog.Application.Abstractions.Identity;
using Microsoft.AspNetCore.Http;

namespace CarLog.Api.Shared.Identity;

/// <summary>
/// <see cref="ICurrentUser"/> read from the "sub" claim of the request's access token.
/// </summary>
internal sealed class HttpCurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    /// <summary>The JWT subject claim that carries the user id.</summary>
    private const string SubjectClaim = "sub";

    /// <inheritdoc />
    public Guid? UserId
    {
        get
        {
            // No request or no valid claim means anonymous
            var value = httpContextAccessor.HttpContext?.User.FindFirst(SubjectClaim)?.Value;

            return Guid.TryParse(value, out var userId) ? userId : null;
        }
    }
}
