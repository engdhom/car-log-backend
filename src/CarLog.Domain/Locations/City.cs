using CarLog.Domain.Common;

namespace CarLog.Domain.Locations;

/// <summary>
/// A city inside a region.
/// </summary>
public sealed class City : BaseEntity
{
    /// <summary>Used by EF Core.</summary>
    private City()
    {
    }

    /// <summary>The region the city belongs to.</summary>
    public Guid RegionId { get; private set; }

    /// <summary>The Arabic name.</summary>
    public string NameAr { get; private set; } = string.Empty;

    /// <summary>The English name.</summary>
    public string NameEn { get; private set; } = string.Empty;
}
