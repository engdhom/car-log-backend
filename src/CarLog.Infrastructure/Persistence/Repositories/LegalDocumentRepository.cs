using CarLog.Application.Abstractions.Persistence;
using CarLog.Domain.Entities;
using CarLog.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CarLog.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core implementation of <see cref="ILegalDocumentRepository"/>.
/// </summary>
internal sealed class LegalDocumentRepository(AppDbContext dbContext) : Repository<LegalDocument>(dbContext), ILegalDocumentRepository
{
    /// <inheritdoc />
    public Task<LegalDocument?> GetCurrentAsync(LegalDocumentKind kind, DateTime now, CancellationToken cancellationToken = default) =>
        // Served by IX_LegalDocuments_Kind_PublishedAt; ties go to the higher version
        Set.AsNoTracking()
            .Where(document => document.Kind == kind && document.PublishedAt <= now)
            .OrderByDescending(document => document.PublishedAt)
            .ThenByDescending(document => document.Version)
            .FirstOrDefaultAsync(cancellationToken);
}
