using CarLog.Domain.Common;

namespace CarLog.Domain.Entities;

/// <summary>
/// A user's acceptance of one legal document version; CreatedAt is the acceptance time (D-23).
/// </summary>
public sealed class LegalDocumentAcceptance : BaseEntity
{
    /// <summary>Used by EF Core.</summary>
    private LegalDocumentAcceptance()
    {
    }

    /// <summary>The user who accepted.</summary>
    public Guid UserId { get; private set; }

    /// <summary>The accepted document version.</summary>
    public Guid LegalDocumentId { get; private set; }

    /// <summary>Records an acceptance.</summary>
    public static LegalDocumentAcceptance Record(Guid userId, Guid legalDocumentId) => new()
    {
        UserId = userId,
        LegalDocumentId = legalDocumentId
    };
}
