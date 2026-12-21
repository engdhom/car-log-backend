using CarLog.Domain.Common;

namespace CarLog.Domain.Entities;

/// <summary>
/// A country in the reference list (D-12).
/// </summary>
public sealed class Country : BaseEntity
{
    /// <summary>Used by EF Core.</summary>
    private Country()
    {
    }

    /// <summary>The ISO 3166-1 alpha-2 code in upper case, such as SA.</summary>
    public string IsoCode { get; private set; } = string.Empty;

    /// <summary>The Arabic name.</summary>
    public string NameAr { get; private set; } = string.Empty;

    /// <summary>The English name.</summary>
    public string NameEn { get; private set; } = string.Empty;

    /// <summary>The international calling code such as +966, or null for a territory without one (D-61).</summary>
    public string? CallingCode { get; private set; }
}
