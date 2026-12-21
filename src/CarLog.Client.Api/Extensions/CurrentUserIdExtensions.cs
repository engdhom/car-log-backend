using CarLog.Application.Abstractions.Identity;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.Accounts.Common;

namespace CarLog.Client.Api.Extensions;

/// <summary>
/// Reads the signed-in user id on protected routes.
/// </summary>
internal static class CurrentUserIdExtensions
{
    /// <summary>Returns the user id from the access token, or throws SessionExpired.</summary>
    public static Guid RequireUserId(this ICurrentUser currentUser) =>
        currentUser.UserId ?? throw new AppException(AccountErrorCodes.SessionExpired, ErrorKind.Unauthorized);
}
