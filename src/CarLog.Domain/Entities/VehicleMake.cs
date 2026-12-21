using CarLog.Domain.Common;

namespace CarLog.Domain.Entities;

/// <summary>
/// A vehicle make in the reference list, such as Toyota (D-46). "Other" is not a row.
/// </summary>
public sealed class VehicleMake : BaseEntity
{
    /// <summary>Used by EF Core.</summary>
    private VehicleMake()
    {
    }

    /// <summary>The Arabic name.</summary>
    public string NameAr { get; private set; } = string.Empty;

    /// <summary>The English name.</summary>
    public string NameEn { get; private set; } = string.Empty;
}
