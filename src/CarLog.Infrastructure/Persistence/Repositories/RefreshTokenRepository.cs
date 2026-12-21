using CarLog.Application.Abstractions.Persistence;
using CarLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarLog.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IRefreshTokenRepository"/>.
/// </summary>
internal sealed class RefreshTokenRepository(AppDbContext dbContext) : Repository<RefreshToken>(dbContext), IRefreshTokenRepository
{
    /// <inheritdoc />
    public Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken cancellationToken = default) =>
        // Served by UX_RefreshTokens_TokenHash
        Set.SingleOrDefaultAsync(token => token.TokenHash == tokenHash, cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<RefreshToken>> GetActiveByFamilyAsync(Guid familyId, CancellationToken cancellationToken = default) =>
        // Served by IX_RefreshTokens_FamilyId_Active
        await Set.Where(token => token.FamilyId == familyId && token.RevokedAt == null).ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<RefreshToken>> GetActiveByUserAsync(Guid userId, CancellationToken cancellationToken = default) =>
        // Served by IX_RefreshTokens_UserId_Active
        await Set.Where(token => token.UserId == userId && token.RevokedAt == null).ToListAsync(cancellationToken);
}
