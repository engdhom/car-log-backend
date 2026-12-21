using CarLog.Domain.Entities;

namespace CarLog.Application.Features.Client.Accounts.Common.ProfileReader;

/// <summary>
/// Builds the profile view of a user with location names and the completion counts.
/// </summary>
internal interface IProfileReader
{
    /// <summary>Returns the profile of the user.</summary>
    Task<ProfileOutDto> ReadAsync(User user, CancellationToken cancellationToken = default);
}
