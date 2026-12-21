using CarLog.Domain.Entities;

namespace CarLog.Application.Abstractions.Persistence;

/// <summary>
/// Data access for failed sign-in attempts.
/// </summary>
public interface IFailedSignInAttemptRepository : IRepository<FailedSignInAttempt>
{
    /// <summary>Returns the creation times of the newest uncleared attempts of an email, newest first.</summary>
    Task<IReadOnlyList<DateTime>> GetLatestUnclearedTimesAsync(string email, int count, CancellationToken cancellationToken = default);

    /// <summary>Returns every uncleared attempt of an email, tracked for changes.</summary>
    Task<IReadOnlyList<FailedSignInAttempt>> GetUnclearedAsync(string email, CancellationToken cancellationToken = default);
}
