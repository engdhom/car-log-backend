using CarLog.Domain.Entities;
using CarLog.Domain.Enums;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CarLog.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Vehicle"/> to vehicles.Vehicles (database/entities/vehicles/Vehicle.md).
/// </summary>
internal sealed class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    /// <summary>The table name, also used in the constraint names.</summary>
    private const string TableName = "Vehicles";

    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Vehicle> builder)
    {
        // Table and check constraints
        builder.ToTable(TableName, "vehicles", table =>
        {
            // Sale state: sale time and transfer code together with Sold only (D-64, D-73)
            table.HasCheckConstraint("CK_Vehicles_Status", "[Status] IN ('Active','Sold')");
            table.HasCheckConstraint("CK_Vehicles_MarkedSoldAt_Consistent",
                "([Status] = 'Sold' AND [MarkedSoldAt] IS NOT NULL AND [TransferCodeHash] IS NOT NULL AND [TransferCodeExpiresAt] IS NOT NULL) " +
                "OR ([Status] = 'Active' AND [MarkedSoldAt] IS NULL AND [TransferCodeHash] IS NULL AND [TransferCodeExpiresAt] IS NULL)");
            table.HasCheckConstraint("CK_Vehicles_TransferCodeExpiresAt_AfterMarkedSold",
                "[TransferCodeExpiresAt] IS NULL OR [TransferCodeExpiresAt] > [MarkedSoldAt]");
            table.HasCheckConstraint("CK_Vehicles_SaleExpiredNotice_RequiresActive", "[SaleExpiredNoticeAt] IS NULL OR [Status] = 'Active'");

            // The model year moves forward with the calendar (D-47)
            table.HasCheckConstraint("CK_Vehicles_ModelYear_Range", "[ModelYear] >= 1950 AND [ModelYear] <= YEAR(SYSUTCDATETIME()) + 1");

            table.HasVehicleDetailsChecks(TableName);
        });

        // Columns
        builder.Property(vehicle => vehicle.Status).IsStoredAsName().HasDefaultValue(VehicleStatus.Active, "DF_Vehicles_Status");
        builder.Property(vehicle => vehicle.TransferCodeHash).HasMaxLength(128).IsUnicode(false);
        builder.Property(vehicle => vehicle.MakeOtherName).HasMaxLength(50);
        builder.Property(vehicle => vehicle.ModelOtherName).HasMaxLength(50);
        builder.Property(vehicle => vehicle.PlateLetters).HasMaxLength(3).UseCollation(VehicleDetailsConventions.PlateLettersCollation).IsRequired();
        builder.Property(vehicle => vehicle.PlateDigits).HasMaxLength(4).IsUnicode(false).IsRequired();
        builder.Property(vehicle => vehicle.Color).IsStoredAsName();
        builder.Property(vehicle => vehicle.ColorOtherName).HasMaxLength(30);
        builder.Property(vehicle => vehicle.Nickname).HasMaxLength(30);
        builder.Property(vehicle => vehicle.Vin).HasMaxLength(17).IsUnicode(false);
        builder.Property(vehicle => vehicle.EngineType).IsStoredAsName();
        builder.Property(vehicle => vehicle.FuelGrade).IsStoredAsName();

        // Reference links, never cascading
        builder.HasOne<VehicleMake>().WithMany().HasForeignKey(vehicle => vehicle.MakeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<VehicleModel>().WithMany().HasForeignKey(vehicle => vehicle.ModelId).OnDelete(DeleteBehavior.Restrict);

        // One plate across the whole system among vehicles that are not deleted (D-49, D-63)
        builder.HasIndex(vehicle => new { vehicle.PlateLetters, vehicle.PlateDigits }).IsUnique()
            .HasFilter(ConfigurationConventions.NotDeletedFilter).HasDatabaseName("UX_Vehicles_Plate");

        // One valid transfer code per hash (FR-14)
        builder.HasIndex(vehicle => vehicle.TransferCodeHash).IsUnique()
            .HasFilter("[TransferCodeHash] IS NOT NULL AND [DeletedAt] IS NULL").HasDatabaseName("UX_Vehicles_TransferCodeHash");
    }
}
