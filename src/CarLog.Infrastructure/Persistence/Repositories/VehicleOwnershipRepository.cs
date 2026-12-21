using CarLog.Application.Abstractions.Persistence;
using CarLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarLog.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IVehicleOwnershipRepository"/>.
/// </summary>
internal sealed class VehicleOwnershipRepository(AppDbContext dbContext)
    : Repository<VehicleOwnership>(dbContext), IVehicleOwnershipRepository
{
    /// <inheritdoc />
    public async Task<VehicleOwnership?> GetCurrentAsync(Guid vehicleId, CancellationToken cancellationToken = default) =>
        // Served by UX_VehicleOwnerships_VehicleId_Current
        await Set.FirstOrDefaultAsync(ownership => ownership.VehicleId == vehicleId && ownership.EndedAt == null, cancellationToken);

    /// <inheritdoc />
    public async Task<OwnedVehicle?> GetOwnedAsync(Guid vehicleId, Guid ownerUserId, CancellationToken cancellationToken = default) =>
        (await QueryOwnedAsync(ownerUserId, vehicleId, cancellationToken)).SingleOrDefault();

    /// <inheritdoc />
    public async Task<IReadOnlyList<OwnedVehicle>> GetAllOwnedAsync(Guid ownerUserId, CancellationToken cancellationToken = default) =>
        // Served by IX_VehicleOwnerships_OwnerUserId_Current
        await QueryOwnedAsync(ownerUserId, vehicleId: null, cancellationToken);

    /// <summary>
    /// The user's open ownerships joined with their vehicles, optionally for one vehicle; both query filters hide
    /// deleted rows. Filtering happens before the join, so EF can translate it.
    /// </summary>
    private async Task<IReadOnlyList<OwnedVehicle>> QueryOwnedAsync(Guid ownerUserId, Guid? vehicleId, CancellationToken cancellationToken)
    {
        var current = Set.Where(ownership => ownership.OwnerUserId == ownerUserId && ownership.EndedAt == null);
        if (vehicleId is { } id)
        {
            current = current.Where(ownership => ownership.VehicleId == id);
        }

        // Tracked pairs, then the record in memory
        var pairs = await current
            .Join(DbContext.Set<Vehicle>(), ownership => ownership.VehicleId, vehicle => vehicle.Id,
                (ownership, vehicle) => new { Ownership = ownership, Vehicle = vehicle })
            .ToListAsync(cancellationToken);

        return pairs.Select(pair => new OwnedVehicle(pair.Vehicle, pair.Ownership)).ToList();
    }
}
