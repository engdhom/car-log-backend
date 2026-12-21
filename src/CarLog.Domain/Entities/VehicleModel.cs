using CarLog.Domain.Common;

namespace CarLog.Domain.Entities;

/// <summary>
/// A model of a make in the reference list, such as Camry (D-46).
/// </summary>
public sealed class VehicleModel : BaseEntity
{
    /// <summary>Used by EF Core.</summary>
    private VehicleModel()
    {
    }

    /// <summary>The make of this model.</summary>
    public Guid MakeId { get; private set; }

    /// <summary>The Arabic name.</summary>
    public string NameAr { get; private set; } = string.Empty;

    /// <summary>The English name.</summary>
    public string NameEn { get; private set; } = string.Empty;
}
