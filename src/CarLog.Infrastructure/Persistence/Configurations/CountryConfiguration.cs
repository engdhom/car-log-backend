using CarLog.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CarLog.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Country"/> to locations.Countries (database/entities/locations/Country.md).
/// </summary>
internal sealed class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        // Table and check constraints
        builder.ToTable("Countries", "locations", table =>
        {
            table.HasCheckConstraint("CK_Countries_IsoCode_Format", "[IsoCode] LIKE '[A-Z][A-Z]' COLLATE Latin1_General_BIN");
            table.HasCheckConstraint("CK_Countries_NameAr_NotEmpty", "LEN(TRIM([NameAr])) > 0");
            table.HasCheckConstraint("CK_Countries_NameEn_NotEmpty", "LEN(TRIM([NameEn])) > 0");
            table.HasCheckConstraint(
                "CK_Countries_CallingCode_Format",
                "[CallingCode] IS NULL OR ([CallingCode] LIKE '+[1-9]%' AND [CallingCode] NOT LIKE '+%[^0-9]%' AND LEN([CallingCode]) BETWEEN 2 AND 5)");
        });

        // Columns
        builder.Property(country => country.IsoCode).HasMaxLength(2).IsFixedLength().IsUnicode(false).IsRequired();
        builder.Property(country => country.NameAr).HasMaxLength(100).IsRequired();
        builder.Property(country => country.NameEn).HasMaxLength(100).IsRequired();
        builder.Property(country => country.CallingCode).HasMaxLength(5).IsUnicode(false);

        // Unique code and names
        builder.HasIndex(country => country.IsoCode).IsUnique()
            .HasFilter(ConfigurationConventions.NotDeletedFilter).HasDatabaseName("UX_Countries_IsoCode");
        builder.HasIndex(country => country.NameAr).IsUnique()
            .HasFilter(ConfigurationConventions.NotDeletedFilter).HasDatabaseName("UX_Countries_NameAr");
        builder.HasIndex(country => country.NameEn).IsUnique()
            .HasFilter(ConfigurationConventions.NotDeletedFilter).HasDatabaseName("UX_Countries_NameEn");
    }
}
