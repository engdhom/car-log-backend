using CarLog.Domain.Entities;
using CarLog.Domain.Enums;

namespace CarLog.Application.Abstractions.Persistence;

/// <summary>
/// Data access for one-time codes.
/// </summary>
public interface IOneTimeCodeRepository : IRepository<OneTimeCode>
{
    /// <summary>Returns the newest code of the user and purpose, tracked for changes, or null.</summary>
    Task<OneTimeCode?> GetLatestAsync(Guid userId, OneTimeCodePurpose purpose, CancellationToken cancellationToken = default);

    /// <summary>Returns the creation times of the user's codes for the purpose created since the given time.</summary>
    Task<IReadOnlyList<DateTime>> GetCreatedTimesSinceAsync(
        Guid userId,
        OneTimeCodePurpose purpose,
        DateTime since,
        CancellationToken cancellationToken = default);
}
