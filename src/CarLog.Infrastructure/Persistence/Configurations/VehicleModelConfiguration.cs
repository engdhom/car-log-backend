using CarLog.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CarLog.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="VehicleModel"/> to vehicles.VehicleModels (database/entities/vehicles/VehicleModel.md).
/// </summary>
internal sealed class VehicleModelConfiguration : IEntityTypeConfiguration<VehicleModel>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<VehicleModel> builder)
    {
        // Table and check constraints
        builder.ToTable("VehicleModels", "vehicles", table =>
        {
            table.HasCheckConstraint("CK_VehicleModels_NameAr_NotEmpty", "LEN(TRIM([NameAr])) > 0");
            table.HasCheckConstraint("CK_VehicleModels_NameEn_NotEmpty", "LEN(TRIM([NameEn])) > 0");
        });

        // Columns
        builder.Property(model => model.NameAr).HasMaxLength(50).IsRequired();
        builder.Property(model => model.NameEn).HasMaxLength(50).IsRequired();

        // Make link, never cascading
        builder.HasOne<VehicleMake>().WithMany().HasForeignKey(model => model.MakeId).OnDelete(DeleteBehavior.Restrict);

        // Models of a make by name; the first also covers the MakeId foreign key
        builder.HasIndex(model => new { model.MakeId, model.NameAr }).IsUnique()
            .HasFilter(ConfigurationConventions.NotDeletedFilter).HasDatabaseName("UX_VehicleModels_MakeId_NameAr");
        builder.HasIndex(model => new { model.MakeId, model.NameEn }).IsUnique()
            .HasFilter(ConfigurationConventions.NotDeletedFilter).HasDatabaseName("UX_VehicleModels_MakeId_NameEn");
    }
}
