using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Features.Client.Vehicles.Common.Dto;
using CarLog.Domain.Enums;

namespace CarLog.Application.Features.Client.Vehicles.Common.VehicleReader;

/// <summary>
/// Default implementation of <see cref="IVehicleReader"/>.
/// </summary>
internal sealed class VehicleReader(IVehicleReferenceRepository references) : IVehicleReader
{
    /// <inheritdoc />
    public async Task<ReferenceNames> LoadNamesAsync(
        IEnumerable<Guid?> makeIds,
        IEnumerable<Guid?> modelIds,
        CancellationToken cancellationToken = default)
    {
        // Only the distinct ids from the list
        var makes = await references.GetMakesByIdsAsync(DistinctIds(makeIds), cancellationToken);
        var models = await references.GetModelsByIdsAsync(DistinctIds(modelIds), cancellationToken);

        return new ReferenceNames(makes, models);
    }

    /// <inheritdoc />
    public async Task<VehicleDetailsOutDto> ReadDetailsAsync(
        OwnedVehicle owned,
        bool transferCodeExpiredNotice,
        CancellationToken cancellationToken = default)
    {
        var vehicle = owned.Vehicle;
        var names = await LoadNamesAsync([vehicle.MakeId], [vehicle.ModelId], cancellationToken);

        // The code itself is never returned here, only its expiry while Sold (D-76)
        return new VehicleDetailsOutDto(
            vehicle.Id,
            vehicle.Nickname,
            names.Make(vehicle.MakeId),
            vehicle.MakeOtherName,
            names.Model(vehicle.ModelId),
            vehicle.ModelOtherName,
            vehicle.ModelYear,
            new PlateDto(vehicle.PlateLetters, vehicle.PlateDigits),
            vehicle.Color,
            vehicle.ColorOtherName,
            vehicle.Status,
            vehicle.MarkedSoldAt,
            vehicle.Vin,
            vehicle.OdometerKm,
            vehicle.EngineType,
            vehicle.FuelGrade,
            owned.Ownership.CreatedAt,
            vehicle.Status == VehicleStatus.Sold ? vehicle.TransferCodeExpiresAt : null,
            transferCodeExpiredNotice);
    }

    /// <summary>The distinct non-null ids.</summary>
    private static Guid[] DistinctIds(IEnumerable<Guid?> ids) => ids.OfType<Guid>().Distinct().ToArray();
}
