using CarLog.Domain.Entities;

namespace CarLog.Application.Abstractions.Persistence;

/// <summary>
/// Data access for wrong transfer codes.
/// </summary>
public interface ITransferCodeFailedAttemptRepository : IRepository<TransferCodeFailedAttempt>
{
    /// <summary>Returns the times of the user's latest wrong codes on the vehicle, newest first.</summary>
    Task<IReadOnlyList<DateTime>> GetLatestTimesAsync(Guid userId, Guid vehicleId, int count, CancellationToken cancellationToken = default);
}
