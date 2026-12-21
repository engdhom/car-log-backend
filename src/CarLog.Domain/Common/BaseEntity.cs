namespace CarLog.Domain.Common;

/// <summary>
/// Base of every entity: a GUID key and the six audit columns.
/// The audit columns are set only by the persistence layer, never by application code.
/// </summary>
public abstract class BaseEntity
{
    /// <summary>The primary key, generated in the application when the entity is created.</summary>
    public Guid Id { get; private set; } = Guid.NewGuid();

    /// <summary>When the row was inserted (UTC).</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Who inserted the row; null means the system.</summary>
    public Guid? CreatedBy { get; private set; }

    /// <summary>When the row was last updated (UTC); null means never.</summary>
    public DateTime? UpdatedAt { get; private set; }

    /// <summary>Who last updated the row; null with a value in UpdatedAt means the system.</summary>
    public Guid? UpdatedBy { get; private set; }

    /// <summary>When the row was soft-deleted (UTC); a value means deleted.</summary>
    public DateTime? DeletedAt { get; private set; }

    /// <summary>Who soft-deleted the row; null with a value in DeletedAt means the system.</summary>
    public Guid? DeletedBy { get; private set; }
}
