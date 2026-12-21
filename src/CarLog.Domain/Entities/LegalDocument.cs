using CarLog.Domain.Common;
using CarLog.Domain.Enums;

namespace CarLog.Domain.Entities;

/// <summary>
/// One published version of a legal document; a published version is never edited.
/// </summary>
public sealed class LegalDocument : BaseEntity
{
    /// <summary>Used by EF Core.</summary>
    private LegalDocument()
    {
    }

    /// <summary>The document kind.</summary>
    public LegalDocumentKind Kind { get; private set; }

    /// <summary>The version number, starting at 1 for each kind.</summary>
    public int Version { get; private set; }

    /// <summary>The document text in Arabic.</summary>
    public string Content { get; private set; } = string.Empty;

    /// <summary>When the version takes effect (UTC).</summary>
    public DateTime PublishedAt { get; private set; }
}
