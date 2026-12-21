using CarLog.Domain.Entities;

namespace CarLog.Application.Abstractions.Persistence;

/// <summary>
/// Data access for vehicles.
/// </summary>
public interface IVehicleRepository : IRepository<Vehicle>
{
    /// <summary>Finds the vehicle that holds a plate (not deleted), tracked, or null (D-49).</summary>
    Task<Vehicle?> GetByPlateAsync(string plateLetters, string plateDigits, CancellationToken cancellationToken = default);

    /// <summary>True when a vehicle that is not deleted already has this transfer code hash.</summary>
    Task<bool> IsTransferCodeHashInUseAsync(string transferCodeHash, CancellationToken cancellationToken = default);
}
