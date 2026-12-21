using CarLog.Domain.Entities;

namespace CarLog.Application.Abstractions.Persistence;

/// <summary>
/// Data access for refresh tokens.
/// </summary>
public interface IRefreshTokenRepository : IRepository<RefreshToken>
{
    /// <summary>Finds a token by its hash, tracked for changes, or null.</summary>
    Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken cancellationToken = default);

    /// <summary>Returns the active (not revoked) tokens of a family, tracked for changes.</summary>
    Task<IReadOnlyList<RefreshToken>> GetActiveByFamilyAsync(Guid familyId, CancellationToken cancellationToken = default);

    /// <summary>Returns the active (not revoked) tokens of a user, tracked for changes.</summary>
    Task<IReadOnlyList<RefreshToken>> GetActiveByUserAsync(Guid userId, CancellationToken cancellationToken = default);
}
