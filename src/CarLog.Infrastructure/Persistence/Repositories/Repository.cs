using CarLog.Application.Abstractions.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CarLog.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core base implementation of <see cref="IRepository{TEntity}"/>.
/// </summary>
/// <typeparam name="TEntity">The entity type.</typeparam>
internal abstract class Repository<TEntity>(AppDbContext dbContext) : IRepository<TEntity> where TEntity : class
{
    /// <summary>The entity set, available to derived repositories.</summary>
    protected DbSet<TEntity> Set => dbContext.Set<TEntity>();

    /// <summary>The database context, for derived repositories that join other tables.</summary>
    protected AppDbContext DbContext => dbContext;

    /// <inheritdoc />
    public async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await Set.FindAsync([id], cancellationToken);

    /// <inheritdoc />
    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default) =>
        await Set.AddAsync(entity, cancellationToken);

    /// <inheritdoc />
    public void Remove(TEntity entity) =>
        // The audit interceptor turns the delete into DeletedAt and DeletedBy
        Set.Remove(entity);
}
