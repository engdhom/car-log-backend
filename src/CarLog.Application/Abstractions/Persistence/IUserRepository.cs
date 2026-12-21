using CarLog.Domain.Entities;

namespace CarLog.Application.Abstractions.Persistence;

/// <summary>
/// Data access for users.
/// </summary>
public interface IUserRepository : IRepository<User>
{
    /// <summary>Finds the active user with this normalised email, tracked for changes, or null.</summary>
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
}
