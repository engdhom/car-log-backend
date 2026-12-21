using CarLog.Application.Abstractions.Persistence;
using CarLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarLog.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core implementation of <see cref="ITransferCodeFailedAttemptRepository"/>.
/// </summary>
internal sealed class TransferCodeFailedAttemptRepository(AppDbContext dbContext)
    : Repository<TransferCodeFailedAttempt>(dbContext), ITransferCodeFailedAttemptRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<DateTime>> GetLatestTimesAsync(
        Guid userId,
        Guid vehicleId,
        int count,
        CancellationToken cancellationToken = default) =>
        // Read-only, served by IX_TransferCodeFailedAttempts_UserId_VehicleId_CreatedAt
        await Set.AsNoTracking()
            .Where(attempt => attempt.UserId == userId && attempt.VehicleId == vehicleId)
            .OrderByDescending(attempt => attempt.CreatedAt)
            .Take(count)
            .Select(attempt => attempt.CreatedAt)
            .ToListAsync(cancellationToken);
}
