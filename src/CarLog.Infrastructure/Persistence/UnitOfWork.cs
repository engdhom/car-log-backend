using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Common.Errors;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CarLog.Infrastructure.Persistence;

/// <summary>
/// EF Core implementation of <see cref="IUnitOfWork"/>.
/// </summary>
internal sealed class UnitOfWork(AppDbContext dbContext) : IUnitOfWork
{
    /// <summary>SQL Server error numbers for a duplicate key in a unique index or constraint.</summary>
    private static readonly int[] DuplicateKeyErrorNumbers = [2601, 2627];

    /// <summary>How long a request waits for a lock held by a parallel request.</summary>
    private const int LockTimeoutMilliseconds = 15_000;

    /// <inheritdoc />
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            // A row version changed under us: the client reloads and tries again (standards 9.1)
            throw new AppException(CommonErrorCodes.ConcurrencyConflict, ErrorKind.Conflict, innerException: exception);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is SqlException sqlException && DuplicateKeyErrorNumbers.Contains(sqlException.Number))
        {
            // A parallel request inserted the same unique value first
            throw new AppException(CommonErrorCodes.ConcurrencyConflict, ErrorKind.Conflict, innerException: exception);
        }
    }

    /// <inheritdoc />
    public async Task ExecuteInTransactionAsync(Func<CancellationToken, Task> work, CancellationToken cancellationToken = default)
    {
        // Commit only when every save inside succeeded; disposing without commit rolls back
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        await work(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task AcquireExclusiveLockAsync(string lockName, CancellationToken cancellationToken = default)
    {
        // The lock belongs to the transaction, so it is released on commit or rollback
        if (dbContext.Database.CurrentTransaction is null)
        {
            throw new InvalidOperationException("An exclusive lock needs an open transaction.");
        }

        // sp_getapplock returns 0 or 1 when granted, a negative value on timeout or error
        var result = new SqlParameter("@result", SqlDbType.Int) { Direction = ParameterDirection.Output };
        await dbContext.Database.ExecuteSqlRawAsync(
            "EXEC @result = sp_getapplock @Resource = @lockName, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = @timeout",
            [new SqlParameter("@lockName", lockName), new SqlParameter("@timeout", LockTimeoutMilliseconds), result],
            cancellationToken);

        if ((int)result.Value < 0)
        {
            throw new InvalidOperationException($"Could not take the lock {lockName} (result {result.Value}).");
        }
    }
}
