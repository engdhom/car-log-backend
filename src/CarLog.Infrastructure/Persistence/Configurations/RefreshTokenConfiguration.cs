using CarLog.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CarLog.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RefreshToken"/> to users.RefreshTokens (database/entities/users/RefreshToken.md).
/// </summary>
internal sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    /// <summary>Filter of the active-token indexes.</summary>
    private const string ActiveFilter = "[RevokedAt] IS NULL AND [DeletedAt] IS NULL";

    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        // Table and check constraints
        builder.ToTable("RefreshTokens", "users", table =>
        {
            table.HasCheckConstraint("CK_RefreshTokens_TokenHash_NotEmpty", "LEN([TokenHash]) > 0");
            table.HasCheckConstraint("CK_RefreshTokens_ExpiresAt_AfterCreatedAt", "[ExpiresAt] > [CreatedAt]");
            table.HasCheckConstraint("CK_RefreshTokens_RevocationReason",
                "[RevocationReason] IS NULL OR [RevocationReason] IN ('Rotated','SignedOut','PasswordReset','ReuseDetected')");
            table.HasCheckConstraint("CK_RefreshTokens_Revocation_Consistent",
                "([RevokedAt] IS NULL AND [RevocationReason] IS NULL) OR ([RevokedAt] IS NOT NULL AND [RevocationReason] IS NOT NULL)");
            table.HasCheckConstraint("CK_RefreshTokens_Replacement_Consistent",
                "[ReplacedByTokenId] IS NULL OR [RevocationReason] = 'Rotated'");
        });

        // Columns
        builder.Property(token => token.TokenHash).HasMaxLength(128).IsUnicode(false).IsRequired();
        builder.Property(token => token.RevocationReason).IsStoredAsName();
        builder.Property(token => token.RowVersion).IsRowVersion();

        // Owner and replacement, never cascading
        builder.HasOne<User>().WithMany().HasForeignKey(token => token.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<RefreshToken>().WithOne()
            .HasForeignKey<RefreshToken>(token => token.ReplacedByTokenId)
            .OnDelete(DeleteBehavior.Restrict);

        // Lookup by token on refresh and sign-out
        builder.HasIndex(token => token.TokenHash)
            .IsUnique()
            .HasFilter(ConfigurationConventions.NotDeletedFilter)
            .HasDatabaseName("UX_RefreshTokens_TokenHash");

        // Revoke every active token of a user (D-20); also covers the UserId foreign key
        builder.HasIndex(token => token.UserId)
            .HasFilter(ActiveFilter)
            .HasDatabaseName("IX_RefreshTokens_UserId_Active");

        // Revoke a family on sign-out or reuse
        builder.HasIndex(token => token.FamilyId)
            .HasFilter(ActiveFilter)
            .HasDatabaseName("IX_RefreshTokens_FamilyId_Active");

        // Replacement foreign key, one replacement per token
        builder.HasIndex(token => token.ReplacedByTokenId)
            .IsUnique()
            .HasFilter("[ReplacedByTokenId] IS NOT NULL")
            .HasDatabaseName("UX_RefreshTokens_ReplacedByTokenId");
    }
}
