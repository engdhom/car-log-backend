using CarLog.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CarLog.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="FailedSignInAttempt"/> to users.FailedSignInAttempts (database/entities/users/FailedSignInAttempt.md).
/// </summary>
internal sealed class FailedSignInAttemptConfiguration : IEntityTypeConfiguration<FailedSignInAttempt>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<FailedSignInAttempt> builder)
    {
        // Table and check constraints
        builder.ToTable("FailedSignInAttempts", "users", table =>
            table.HasCheckConstraint("CK_FailedSignInAttempts_Email_NotEmpty", "LEN([Email]) > 0"));

        // Columns
        builder.Property(attempt => attempt.Email).HasMaxLength(256).IsRequired();

        // Latest uncleared attempts of an email, for the sign-in lock (D-7)
        builder.HasIndex(attempt => new { attempt.Email, attempt.CreatedAt })
            .IsDescending(false, true)
            .HasFilter("[ClearedAt] IS NULL AND [DeletedAt] IS NULL")
            .HasDatabaseName("IX_FailedSignInAttempts_Email_CreatedAt");
    }
}
