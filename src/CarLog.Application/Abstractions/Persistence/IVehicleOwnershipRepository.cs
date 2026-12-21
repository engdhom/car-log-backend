using CarLog.Domain.Entities;

namespace CarLog.Application.Abstractions.Persistence;

/// <summary>
/// Data access for vehicle ownerships; the open ownership is the current owner.
/// </summary>
public interface IVehicleOwnershipRepository : IRepository<VehicleOwnership>
{
    /// <summary>Returns the current ownership of a vehicle, tracked, or null.</summary>
    Task<VehicleOwnership?> GetCurrentAsync(Guid vehicleId, CancellationToken cancellationToken = default);

    /// <summary>Returns the vehicle when the user is its current owner and it is not deleted, tracked, or null.</summary>
    Task<OwnedVehicle?> GetOwnedAsync(Guid vehicleId, Guid ownerUserId, CancellationToken cancellationToken = default);

    /// <summary>Returns every vehicle the user currently owns, tracked.</summary>
    Task<IReadOnlyList<OwnedVehicle>> GetAllOwnedAsync(Guid ownerUserId, CancellationToken cancellationToken = default);
}
