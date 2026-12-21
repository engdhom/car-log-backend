using CarLog.Application.Abstractions.Persistence;
using CarLog.Domain.Entities;

namespace CarLog.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core implementation of <see cref="ILegalDocumentAcceptanceRepository"/>.
/// </summary>
internal sealed class LegalDocumentAcceptanceRepository(AppDbContext dbContext)
    : Repository<LegalDocumentAcceptance>(dbContext), ILegalDocumentAcceptanceRepository;
