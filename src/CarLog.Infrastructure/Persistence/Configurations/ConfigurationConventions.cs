using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLog.Infrastructure.Persistence.Configurations;

/// <summary>
/// Small helpers that apply the database standards the same way in every configuration.
/// </summary>
internal static class ConfigurationConventions
{
    /// <summary>The filter that every unique index uses (standards 7).</summary>
    public const string NotDeletedFilter = "[DeletedAt] IS NULL";

    /// <summary>Stores an enum by name in varchar(50) (standards 9).</summary>
    public static PropertyBuilder<TEnum> IsStoredAsName<TEnum>(this PropertyBuilder<TEnum> property) =>
        property.HasConversion<string>().HasMaxLength(50).IsUnicode(false);
}
