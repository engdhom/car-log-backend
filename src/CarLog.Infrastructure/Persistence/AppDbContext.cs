using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Linq.Expressions;
using CarLog.Domain.Common;
using Microsoft.EntityFrameworkCore;
using CarLog.Infrastructure.Persistence.Converters;

namespace CarLog.Infrastructure.Persistence;

/// <summary>
/// EF Core database context for SQL Server.
/// </summary>
internal sealed class AppDbContext : DbContext
{
    /// <summary>Creates the context; rows are only soft deleted, so EF never cascades a delete to tracked rows.</summary>
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        // Every foreign key is NO ACTION and a delete becomes DeletedAt (standards 7, 10)
        ChangeTracker.CascadeDeleteTiming = CascadeTiming.Never;
        ChangeTracker.DeleteOrphansTiming = CascadeTiming.Never;
    }

    /// <summary>The database collation (standards 9.2).</summary>
    private const string DatabaseCollation = "Arabic_100_CI_AS_SC_UTF8";

    /// <summary>Column order of the audit columns, so they come last in every table.</summary>
    private static readonly string[] AuditColumns =
    [
        nameof(BaseEntity.CreatedAt),
        nameof(BaseEntity.CreatedBy),
        nameof(BaseEntity.UpdatedAt),
        nameof(BaseEntity.UpdatedBy),
        nameof(BaseEntity.DeletedAt),
        nameof(BaseEntity.DeletedBy)
    ];

    /// <inheritdoc />
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Every DateTime is datetime2(3) in UTC, and is read back with DateTimeKind.Utc
        configurationBuilder.Properties<DateTime>()
            .HavePrecision(3)
            .HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<DateTime?>()
            .HavePrecision(3)
            .HaveConversion<UtcNullableDateTimeConverter>();
    }

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation(DatabaseCollation);

        // Apply all IEntityTypeConfiguration classes in this assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Rules shared by every entity: column order and the soft-delete filter
        foreach (var entityType in modelBuilder.Model.GetEntityTypes()
                     .Where(entityType => typeof(BaseEntity).IsAssignableFrom(entityType.ClrType)))
        {
            var entityBuilder = modelBuilder.Entity(entityType.ClrType);

            // Id first, then the entity's own columns in declaration order, audit columns last (standards 2)
            entityBuilder.Property(nameof(BaseEntity.Id)).HasColumnOrder(0);
            var ownColumns = entityType.ClrType.GetProperties()
                .Where(property => property.DeclaringType == entityType.ClrType
                    && entityType.FindProperty(property.Name) is not null)
                .ToList();
            for (var index = 0; index < ownColumns.Count; index++)
            {
                entityBuilder.Property(ownColumns[index].Name).HasColumnOrder(1 + index);
            }

            for (var index = 0; index < AuditColumns.Length; index++)
            {
                entityBuilder.Property(AuditColumns[index]).HasColumnOrder(1000 + index);
            }

            // Global query filter: DeletedAt IS NULL
            entityBuilder.HasQueryFilter(CreateNotDeletedFilter(entityType.ClrType));
        }
    }

    /// <summary>Builds "entity => entity.DeletedAt == null" for the given entity type.</summary>
    private static LambdaExpression CreateNotDeletedFilter(Type entityType)
    {
        var parameter = Expression.Parameter(entityType, "entity");
        var deletedAt = Expression.Property(parameter, nameof(BaseEntity.DeletedAt));
        var isNull = Expression.Equal(deletedAt, Expression.Constant(null, typeof(DateTime?)));

        return Expression.Lambda(isNull, parameter);
    }
}
