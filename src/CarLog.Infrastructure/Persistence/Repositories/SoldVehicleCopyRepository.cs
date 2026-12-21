using CarLog.Application.Abstractions.Persistence;
using CarLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarLog.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core implementation of <see cref="ISoldVehicleCopyRepository"/>.
/// </summary>
internal sealed class SoldVehicleCopyRepository(AppDbContext dbContext)
    : Repository<SoldVehicleCopy>(dbContext), ISoldVehicleCopyRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<SoldVehicleCopy>> GetAllOwnedAsync(Guid ownerUserId, CancellationToken cancellationToken = default) =>
        // Served by IX_SoldVehicleCopies_OwnerUserId_MarkedSoldAt
        await Set.AsNoTracking()
            .Where(copy => copy.OwnerUserId == ownerUserId)
            .OrderByDescending(copy => copy.MarkedSoldAt)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<SoldVehicleCopy?> GetOwnedAsync(Guid copyId, Guid ownerUserId, CancellationToken cancellationToken = default) =>
        await Set.FirstOrDefaultAsync(copy => copy.Id == copyId && copy.OwnerUserId == ownerUserId, cancellationToken);
}
