using CarLog.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CarLog.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SoldVehicleCopy"/> to vehicles.SoldVehicleCopies (database/entities/vehicles/SoldVehicleCopy.md).
/// </summary>
internal sealed class SoldVehicleCopyConfiguration : IEntityTypeConfiguration<SoldVehicleCopy>
{
    /// <summary>The table name, also used in the constraint names.</summary>
    private const string TableName = "SoldVehicleCopies";

    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<SoldVehicleCopy> builder)
    {
        // Table and check constraints; the year has no upper limit, the copy is from the past
        builder.ToTable(TableName, "vehicles", table =>
        {
            table.HasCheckConstraint("CK_SoldVehicleCopies_ModelYear_Range", "[ModelYear] >= 1950");
            table.HasVehicleDetailsChecks(TableName);
        });

        // Columns, the same types as Vehicles
        builder.Property(copy => copy.MakeOtherName).HasMaxLength(50);
        builder.Property(copy => copy.ModelOtherName).HasMaxLength(50);
        builder.Property(copy => copy.PlateLetters).HasMaxLength(3).UseCollation(VehicleDetailsConventions.PlateLettersCollation).IsRequired();
        builder.Property(copy => copy.PlateDigits).HasMaxLength(4).IsUnicode(false).IsRequired();
        builder.Property(copy => copy.Color).IsStoredAsName();
        builder.Property(copy => copy.ColorOtherName).HasMaxLength(30);
        builder.Property(copy => copy.Nickname).HasMaxLength(30);
        builder.Property(copy => copy.Vin).HasMaxLength(17).IsUnicode(false);
        builder.Property(copy => copy.EngineType).IsStoredAsName();
        builder.Property(copy => copy.FuelGrade).IsStoredAsName();

        // Links, never cascading; no link to Vehicles, so the copy never reaches the live row
        builder.HasOne<VehicleOwnership>().WithOne()
            .HasForeignKey<SoldVehicleCopy>(copy => copy.VehicleOwnershipId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<User>().WithMany().HasForeignKey(copy => copy.OwnerUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<VehicleMake>().WithMany().HasForeignKey(copy => copy.MakeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<VehicleModel>().WithMany().HasForeignKey(copy => copy.ModelId).OnDelete(DeleteBehavior.Restrict);

        // One copy per ended ownership
        builder.HasIndex(copy => copy.VehicleOwnershipId).IsUnique().HasDatabaseName("UX_SoldVehicleCopies_VehicleOwnershipId");

        // The seller's copies in "My vehicles", newest sale first; also covers the OwnerUserId foreign key
        builder.HasIndex(copy => new { copy.OwnerUserId, copy.MarkedSoldAt }).IsDescending(false, true)
            .HasFilter(ConfigurationConventions.NotDeletedFilter).HasDatabaseName("IX_SoldVehicleCopies_OwnerUserId_MarkedSoldAt");
    }
}
