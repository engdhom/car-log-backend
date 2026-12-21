using CarLog.Domain.Legal;
using CarLog.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLog.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="LegalDocumentAcceptance"/> to legal.LegalDocumentAcceptances
/// (database/entities/legal/LegalDocumentAcceptance.md).
/// </summary>
internal sealed class LegalDocumentAcceptanceConfiguration : IEntityTypeConfiguration<LegalDocumentAcceptance>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<LegalDocumentAcceptance> builder)
    {
        builder.ToTable("LegalDocumentAcceptances", "legal");

        // User and document links, never cascading
        builder.HasOne<User>().WithMany().HasForeignKey(acceptance => acceptance.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<LegalDocument>().WithMany().HasForeignKey(acceptance => acceptance.LegalDocumentId).OnDelete(DeleteBehavior.Restrict);

        // Has the user accepted a version; also covers the UserId foreign key
        builder.HasIndex(acceptance => new { acceptance.UserId, acceptance.LegalDocumentId })
            .HasFilter(ConfigurationConventions.NotDeletedFilter)
            .HasDatabaseName("IX_LegalDocumentAcceptances_UserId_LegalDocumentId");
    }
}
