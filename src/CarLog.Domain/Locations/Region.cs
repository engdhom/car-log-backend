using CarLog.Domain.Common;

namespace CarLog.Domain.Locations;

/// <summary>
/// An administrative region inside a country.
/// </summary>
public sealed class Region : BaseEntity
{
    /// <summary>Used by EF Core.</summary>
    private Region()
    {
    }

    /// <summary>The country the region belongs to.</summary>
    public Guid CountryId { get; private set; }

    /// <summary>The Arabic name.</summary>
    public string NameAr { get; private set; } = string.Empty;

    /// <summary>The English name.</summary>
    public string NameEn { get; private set; } = string.Empty;
}
