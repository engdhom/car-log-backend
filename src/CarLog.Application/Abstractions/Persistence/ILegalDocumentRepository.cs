using CarLog.Domain.Entities;
using CarLog.Domain.Enums;

namespace CarLog.Application.Abstractions.Persistence;

/// <summary>
/// Data access for legal document versions.
/// </summary>
public interface ILegalDocumentRepository : IRepository<LegalDocument>
{
    /// <summary>Returns the version in effect now: the newest published one, or null.</summary>
    Task<LegalDocument?> GetCurrentAsync(LegalDocumentKind kind, DateTime now, CancellationToken cancellationToken = default);
}
