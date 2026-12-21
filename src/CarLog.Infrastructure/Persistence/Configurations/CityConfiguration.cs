using CarLog.Domain.Locations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLog.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="City"/> to locations.Cities (database/entities/locations/City.md).
/// </summary>
internal sealed class CityConfiguration : IEntityTypeConfiguration<City>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<City> builder)
    {
        // Table and check constraints
        builder.ToTable("Cities", "locations", table =>
        {
            table.HasCheckConstraint("CK_Cities_NameAr_NotEmpty", "LEN(TRIM([NameAr])) > 0");
            table.HasCheckConstraint("CK_Cities_NameEn_NotEmpty", "LEN(TRIM([NameEn])) > 0");
        });

        // Columns
        builder.Property(city => city.NameAr).HasMaxLength(100).IsRequired();
        builder.Property(city => city.NameEn).HasMaxLength(100).IsRequired();

        // Region link, never cascading
        builder.HasOne<Region>().WithMany().HasForeignKey(city => city.RegionId).OnDelete(DeleteBehavior.Restrict);

        // Cities of a region by name; the first also covers the RegionId foreign key
        builder.HasIndex(city => new { city.RegionId, city.NameAr }).IsUnique()
            .HasFilter(ConfigurationConventions.NotDeletedFilter).HasDatabaseName("UX_Cities_RegionId_NameAr");
        builder.HasIndex(city => new { city.RegionId, city.NameEn }).IsUnique()
            .HasFilter(ConfigurationConventions.NotDeletedFilter).HasDatabaseName("UX_Cities_RegionId_NameEn");
    }
}
