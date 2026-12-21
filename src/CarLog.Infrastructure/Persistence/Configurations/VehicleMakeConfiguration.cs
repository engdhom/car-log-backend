using CarLog.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CarLog.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="VehicleMake"/> to vehicles.VehicleMakes (database/entities/vehicles/VehicleMake.md).
/// </summary>
internal sealed class VehicleMakeConfiguration : IEntityTypeConfiguration<VehicleMake>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<VehicleMake> builder)
    {
        // Table and check constraints
        builder.ToTable("VehicleMakes", "vehicles", table =>
        {
            table.HasCheckConstraint("CK_VehicleMakes_NameAr_NotEmpty", "LEN(TRIM([NameAr])) > 0");
            table.HasCheckConstraint("CK_VehicleMakes_NameEn_NotEmpty", "LEN(TRIM([NameEn])) > 0");
        });

        // Columns
        builder.Property(make => make.NameAr).HasMaxLength(50).IsRequired();
        builder.Property(make => make.NameEn).HasMaxLength(50).IsRequired();

        // Unique names
        builder.HasIndex(make => make.NameAr).IsUnique()
            .HasFilter(ConfigurationConventions.NotDeletedFilter).HasDatabaseName("UX_VehicleMakes_NameAr");
        builder.HasIndex(make => make.NameEn).IsUnique()
            .HasFilter(ConfigurationConventions.NotDeletedFilter).HasDatabaseName("UX_VehicleMakes_NameEn");
    }
}
