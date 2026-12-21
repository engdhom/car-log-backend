using CarLog.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CarLog.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="TransferCodeFailedAttempt"/> to vehicles.TransferCodeFailedAttempts
/// (database/entities/vehicles/TransferCodeFailedAttempt.md).
/// </summary>
internal sealed class TransferCodeFailedAttemptConfiguration : IEntityTypeConfiguration<TransferCodeFailedAttempt>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<TransferCodeFailedAttempt> builder)
    {
        // Table
        builder.ToTable("TransferCodeFailedAttempts", "vehicles");

        // User and vehicle, never cascading
        builder.HasOne<User>().WithMany().HasForeignKey(attempt => attempt.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Vehicle>().WithMany().HasForeignKey(attempt => attempt.VehicleId).OnDelete(DeleteBehavior.Restrict);

        // The latest attempts of a user on a vehicle (D-73); also covers the UserId foreign key
        builder.HasIndex(attempt => new { attempt.UserId, attempt.VehicleId, attempt.CreatedAt }).IsDescending(false, false, true)
            .HasFilter(ConfigurationConventions.NotDeletedFilter).HasDatabaseName("IX_TransferCodeFailedAttempts_UserId_VehicleId_CreatedAt");
    }
}
