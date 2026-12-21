using CarLog.Application.Abstractions.Persistence;
using CarLog.Domain.Entities;
using CarLog.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CarLog.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IOneTimeCodeRepository"/>.
/// </summary>
internal sealed class OneTimeCodeRepository(AppDbContext dbContext) : Repository<OneTimeCode>(dbContext), IOneTimeCodeRepository
{
    /// <inheritdoc />
    public Task<OneTimeCode?> GetLatestAsync(Guid userId, OneTimeCodePurpose purpose, CancellationToken cancellationToken = default) =>
        // Served by IX_OneTimeCodes_UserId_Purpose_CreatedAt
        Set.Where(code => code.UserId == userId && code.Purpose == purpose)
            .OrderByDescending(code => code.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<DateTime>> GetCreatedTimesSinceAsync(
        Guid userId,
        OneTimeCodePurpose purpose,
        DateTime since,
        CancellationToken cancellationToken = default) =>
        // Read-only, served by the same index
        await Set.AsNoTracking()
            .Where(code => code.UserId == userId && code.Purpose == purpose && code.CreatedAt > since)
            .OrderBy(code => code.CreatedAt)
            .Select(code => code.CreatedAt)
            .ToListAsync(cancellationToken);
}
