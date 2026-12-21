namespace CarLog.Application.Abstractions.Persistence;

/// <summary>
/// Commits all staged changes as one transaction.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>Saves pending changes to the database.</summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
