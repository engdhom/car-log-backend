using CarLog.Application.Abstractions.Persistence;
using CarLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarLog.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IVehicleRepository"/>.
/// </summary>
internal sealed class VehicleRepository(AppDbContext dbContext) : Repository<Vehicle>(dbContext), IVehicleRepository
{
    /// <inheritdoc />
    public async Task<Vehicle?> GetByPlateAsync(string plateLetters, string plateDigits, CancellationToken cancellationToken = default) =>
        // Served by UX_Vehicles_Plate; deleted vehicles are filtered out
        await Set.FirstOrDefaultAsync(
            vehicle => vehicle.PlateLetters == plateLetters && vehicle.PlateDigits == plateDigits,
            cancellationToken);

    /// <inheritdoc />
    public async Task<bool> IsTransferCodeHashInUseAsync(string transferCodeHash, CancellationToken cancellationToken = default) =>
        // Served by UX_Vehicles_TransferCodeHash
        await Set.AnyAsync(vehicle => vehicle.TransferCodeHash == transferCodeHash, cancellationToken);
}
