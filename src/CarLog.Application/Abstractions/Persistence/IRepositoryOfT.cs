namespace CarLog.Application.Abstractions.Persistence;

/// <summary>
/// Common data operations for an entity.
/// </summary>
/// <typeparam name="TEntity">The entity type.</typeparam>
public interface IRepository<TEntity> : IRepository where TEntity : class
{
    /// <summary>Finds an entity by its id, or null if not found.</summary>
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Stages a new entity for insert.</summary>
    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>Stages a soft delete; the row stays as history (standards: no hard delete).</summary>
    void Remove(TEntity entity);
}
