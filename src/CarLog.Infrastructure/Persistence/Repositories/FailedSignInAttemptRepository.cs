using CarLog.Application.Abstractions.Persistence;
using CarLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarLog.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IFailedSignInAttemptRepository"/>.
/// </summary>
internal sealed class FailedSignInAttemptRepository(AppDbContext dbContext)
    : Repository<FailedSignInAttempt>(dbContext), IFailedSignInAttemptRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<DateTime>> GetLatestUnclearedTimesAsync(
        string email,
        int count,
        CancellationToken cancellationToken = default) =>
        // Read-only, served by IX_FailedSignInAttempts_Email_CreatedAt
        await Set.AsNoTracking()
            .Where(attempt => attempt.Email == email && attempt.ClearedAt == null)
            .OrderByDescending(attempt => attempt.CreatedAt)
            .Take(count)
            .Select(attempt => attempt.CreatedAt)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<FailedSignInAttempt>> GetUnclearedAsync(string email, CancellationToken cancellationToken = default) =>
        // Served by the same filtered index
        await Set.Where(attempt => attempt.Email == email && attempt.ClearedAt == null).ToListAsync(cancellationToken);
}
