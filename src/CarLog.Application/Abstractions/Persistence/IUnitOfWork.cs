namespace CarLog.Application.Abstractions.Persistence;

/// <summary>
/// Commits all staged changes as one transaction.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>Saves pending changes to the database.</summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Runs work that saves more than once in one database transaction: everything is kept or nothing.
    /// </summary>
    Task ExecuteInTransactionAsync(Func<CancellationToken, Task> work, CancellationToken cancellationToken = default);
}
