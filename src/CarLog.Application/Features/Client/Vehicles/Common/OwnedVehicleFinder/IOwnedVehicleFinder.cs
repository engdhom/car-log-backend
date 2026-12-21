using CarLog.Application.Abstractions.Persistence;

namespace CarLog.Application.Features.Client.Vehicles.Common.OwnedVehicleFinder;

/// <summary>
/// Loads a vehicle of the signed-in user and applies an expired sale first (D-74).
/// </summary>
internal interface IOwnedVehicleFinder
{
    /// <summary>Returns the vehicle and ownership, tracked, or throws VehicleNotFound.</summary>
    Task<OwnedVehicle> GetAsync(Guid vehicleId, Guid userId, CancellationToken cancellationToken = default);
}
