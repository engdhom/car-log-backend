using CarLog.Domain.Locations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLog.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Region"/> to locations.Regions (database/entities/locations/Region.md).
/// </summary>
internal sealed class RegionConfiguration : IEntityTypeConfiguration<Region>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Region> builder)
    {
        // Table and check constraints
        builder.ToTable("Regions", "locations", table =>
        {
            table.HasCheckConstraint("CK_Regions_NameAr_NotEmpty", "LEN(TRIM([NameAr])) > 0");
            table.HasCheckConstraint("CK_Regions_NameEn_NotEmpty", "LEN(TRIM([NameEn])) > 0");
        });

        // Columns
        builder.Property(region => region.NameAr).HasMaxLength(100).IsRequired();
        builder.Property(region => region.NameEn).HasMaxLength(100).IsRequired();

        // Country link, never cascading
        builder.HasOne<Country>().WithMany().HasForeignKey(region => region.CountryId).OnDelete(DeleteBehavior.Restrict);

        // Regions of a country by name; the first also covers the CountryId foreign key
        builder.HasIndex(region => new { region.CountryId, region.NameAr }).IsUnique()
            .HasFilter(ConfigurationConventions.NotDeletedFilter).HasDatabaseName("UX_Regions_CountryId_NameAr");
        builder.HasIndex(region => new { region.CountryId, region.NameEn }).IsUnique()
            .HasFilter(ConfigurationConventions.NotDeletedFilter).HasDatabaseName("UX_Regions_CountryId_NameEn");
    }
}
