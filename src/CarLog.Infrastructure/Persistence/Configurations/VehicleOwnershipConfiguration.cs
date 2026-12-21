using CarLog.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CarLog.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="VehicleOwnership"/> to vehicles.VehicleOwnerships (database/entities/vehicles/VehicleOwnership.md).
/// </summary>
internal sealed class VehicleOwnershipConfiguration : IEntityTypeConfiguration<VehicleOwnership>
{
    /// <summary>Filter of the current-ownership indexes.</summary>
    private const string CurrentFilter = "[EndedAt] IS NULL AND [DeletedAt] IS NULL";

    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<VehicleOwnership> builder)
    {
        // Table and check constraints
        builder.ToTable("VehicleOwnerships", "vehicles", table =>
        {
            table.HasCheckConstraint("CK_VehicleOwnerships_EndReason", "[EndReason] IS NULL OR [EndReason] IN ('Sold','Deleted')");
            table.HasCheckConstraint("CK_VehicleOwnerships_End_Consistent",
                "([EndedAt] IS NULL AND [EndReason] IS NULL) OR ([EndedAt] IS NOT NULL AND [EndReason] IS NOT NULL)");
        });

        // Columns
        builder.Property(ownership => ownership.EndReason).IsStoredAsName();

        // Vehicle and owner, never cascading
        builder.HasOne<Vehicle>().WithMany().HasForeignKey(ownership => ownership.VehicleId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<User>().WithMany().HasForeignKey(ownership => ownership.OwnerUserId).OnDelete(DeleteBehavior.Restrict);

        // Exactly one current owner per vehicle; the second buyer at the same moment is refused (FR-14)
        builder.HasIndex(ownership => ownership.VehicleId).IsUnique()
            .HasFilter(CurrentFilter).HasDatabaseName("UX_VehicleOwnerships_VehicleId_Current");

        // "My vehicles", newest first; also covers the OwnerUserId foreign key
        builder.HasIndex(ownership => new { ownership.OwnerUserId, ownership.CreatedAt }).IsDescending(false, true)
            .HasFilter(CurrentFilter).HasDatabaseName("IX_VehicleOwnerships_OwnerUserId_Current");

        // Owner history of a vehicle; also covers the VehicleId foreign key
        builder.HasIndex(ownership => new { ownership.VehicleId, ownership.CreatedAt })
            .HasFilter(ConfigurationConventions.NotDeletedFilter).HasDatabaseName("IX_VehicleOwnerships_VehicleId");
    }
}
