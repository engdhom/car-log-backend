using CarLog.Application.Abstractions.Identity;
using CarLog.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CarLog.Infrastructure.Persistence.Interceptors;

/// <summary>
/// The only place that writes the six audit columns of <see cref="BaseEntity"/>,
/// and that turns a delete into a soft delete.
/// </summary>
internal sealed class AuditInterceptor(ICurrentUser currentUser, TimeProvider timeProvider) : SaveChangesInterceptor
{
    /// <inheritdoc />
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context is not null)
        {
            ApplyAudit(eventData.Context);
        }

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    /// <inheritdoc />
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        if (eventData.Context is not null)
        {
            ApplyAudit(eventData.Context);
        }

        return base.SavingChanges(eventData, result);
    }

    /// <summary>Sets the audit columns of every added, modified or deleted entity.</summary>
    private void ApplyAudit(DbContext context)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var userId = currentUser.UserId;

        foreach (var entry in context.ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                // New row: creation time and creator
                case EntityState.Added:
                    entry.Property(nameof(BaseEntity.CreatedAt)).CurrentValue = now;
                    entry.Property(nameof(BaseEntity.CreatedBy)).CurrentValue = userId;
                    break;

                // Changed row: last update time and updater
                case EntityState.Modified:
                    entry.Property(nameof(BaseEntity.UpdatedAt)).CurrentValue = now;
                    entry.Property(nameof(BaseEntity.UpdatedBy)).CurrentValue = userId;
                    break;

                // Deleted row: keep it and mark it deleted instead (soft delete)
                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entry.Property(nameof(BaseEntity.DeletedAt)).CurrentValue = now;
                    entry.Property(nameof(BaseEntity.DeletedBy)).CurrentValue = userId;
                    break;
            }
        }
    }
}
