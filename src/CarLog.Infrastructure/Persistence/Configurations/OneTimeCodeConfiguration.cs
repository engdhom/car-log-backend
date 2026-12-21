using CarLog.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CarLog.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="OneTimeCode"/> to users.OneTimeCodes (database/entities/users/OneTimeCode.md).
/// </summary>
internal sealed class OneTimeCodeConfiguration : IEntityTypeConfiguration<OneTimeCode>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<OneTimeCode> builder)
    {
        // Table and check constraints
        builder.ToTable("OneTimeCodes", "users", table =>
        {
            table.HasCheckConstraint("CK_OneTimeCodes_Purpose", "[Purpose] IN ('EmailConfirmation','PasswordReset')");
            table.HasCheckConstraint("CK_OneTimeCodes_CodeHash_NotEmpty", "LEN([CodeHash]) > 0");
            table.HasCheckConstraint("CK_OneTimeCodes_ExpiresAt_AfterCreatedAt", "[ExpiresAt] > [CreatedAt]");
            table.HasCheckConstraint("CK_OneTimeCodes_FailedAttemptCount_Range", "[FailedAttemptCount] BETWEEN 0 AND 5");
            table.HasCheckConstraint("CK_OneTimeCodes_RevocationReason",
                "[RevocationReason] IS NULL OR [RevocationReason] IN ('ReplacedByNewCode','TooManyAttempts')");
            table.HasCheckConstraint("CK_OneTimeCodes_Revocation_Consistent",
                "([RevokedAt] IS NULL AND [RevocationReason] IS NULL) OR ([RevokedAt] IS NOT NULL AND [RevocationReason] IS NOT NULL)");
            table.HasCheckConstraint("CK_OneTimeCodes_ConsumedOrRevoked", "[ConsumedAt] IS NULL OR [RevokedAt] IS NULL");
        });

        // Columns
        builder.Property(code => code.Purpose).IsStoredAsName().IsRequired();
        builder.Property(code => code.CodeHash).HasMaxLength(128).IsUnicode(false).IsRequired();
        builder.Property(code => code.FailedAttemptCount).HasDefaultValue(0, "DF_OneTimeCodes_FailedAttemptCount");
        builder.Property(code => code.RevocationReason).IsStoredAsName();
        builder.Property(code => code.RowVersion).IsRowVersion();
        builder.Ignore(code => code.AttemptsLeft);

        // Owner, never cascading
        builder.HasOne<User>().WithMany().HasForeignKey(code => code.UserId).OnDelete(DeleteBehavior.Restrict);

        // One active code per user and purpose
        builder.HasIndex(code => new { code.UserId, code.Purpose })
            .IsUnique()
            .HasFilter("[ConsumedAt] IS NULL AND [RevokedAt] IS NULL AND [DeletedAt] IS NULL")
            .HasDatabaseName("UX_OneTimeCodes_UserId_Purpose_Active");

        // Resend cooldown and the hourly limit; also covers the UserId foreign key
        builder.HasIndex(code => new { code.UserId, code.Purpose, code.CreatedAt })
            .IsDescending(false, false, true)
            .HasFilter(ConfigurationConventions.NotDeletedFilter)
            .HasDatabaseName("IX_OneTimeCodes_UserId_Purpose_CreatedAt");
    }
}
