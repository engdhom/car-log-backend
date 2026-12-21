using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Common.Errors;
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
}
