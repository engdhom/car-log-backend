using CarLog.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CarLog.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="LegalDocument"/> to legal.LegalDocuments (database/entities/legal/LegalDocument.md).
/// </summary>
internal sealed class LegalDocumentConfiguration : IEntityTypeConfiguration<LegalDocument>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<LegalDocument> builder)
    {
        // Table and check constraints
        builder.ToTable("LegalDocuments", "legal", table =>
        {
            table.HasCheckConstraint("CK_LegalDocuments_Kind", "[Kind] IN ('Terms','Privacy')");
            table.HasCheckConstraint("CK_LegalDocuments_Version_Positive", "[Version] >= 1");
            table.HasCheckConstraint("CK_LegalDocuments_Content_NotEmpty", "LEN(TRIM([Content])) > 0");
        });

        // Columns; Content is nvarchar(max) by a documented exception
        builder.Property(document => document.Kind).IsStoredAsName().IsRequired();
        builder.Property(document => document.Content).IsRequired();

        // No duplicate version per kind
        builder.HasIndex(document => new { document.Kind, document.Version }).IsUnique()
            .HasFilter(ConfigurationConventions.NotDeletedFilter).HasDatabaseName("UX_LegalDocuments_Kind_Version");

        // Current version per kind
        builder.HasIndex(document => new { document.Kind, document.PublishedAt })
            .IsDescending(false, true)
            .HasFilter(ConfigurationConventions.NotDeletedFilter)
            .HasDatabaseName("IX_LegalDocuments_Kind_PublishedAt");
    }
}
