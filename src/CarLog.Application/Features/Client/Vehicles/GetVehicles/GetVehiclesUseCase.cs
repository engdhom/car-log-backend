using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Common.Enums;
using CarLog.Application.Features.Client.Vehicles.Common.Dto;
using CarLog.Application.Features.Client.Vehicles.Common.VehicleReader;
using CarLog.Application.Features.Client.Vehicles.GetVehicles.Dto;
using CarLog.Domain.Entities;
using CarLog.Domain.Enums;

namespace CarLog.Application.Features.Client.Vehicles.GetVehicles;

/// <summary>
/// Default implementation of <see cref="IGetVehiclesUseCase"/>.
/// </summary>
internal sealed class GetVehiclesUseCase(
    IVehicleOwnershipRepository ownerships,
    ISoldVehicleCopyRepository soldVehicleCopies,
    IVehicleReader vehicleReader,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IGetVehiclesUseCase
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<VehicleCardOutDto>> ExecuteAsync(GetVehiclesInDto input, CancellationToken cancellationToken = default)
    {
        // Owned vehicles; expired sales return to Active first (D-74)
        var owned = await ownerships.GetAllOwnedAsync(input.UserId, cancellationToken);
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var expiredCount = owned.Count(item => item.Vehicle.ExpireSaleIfDue(now));
        if (expiredCount > 0)
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        // The seller's copies and the names they all use
        var copies = await soldVehicleCopies.GetAllOwnedAsync(input.UserId, cancellationToken);
        var names = await vehicleReader.LoadNamesAsync(
            owned.Select(item => item.Vehicle.MakeId).Concat(copies.Select(copy => copy.MakeId)),
            owned.Select(item => item.Vehicle.ModelId).Concat(copies.Select(copy => copy.ModelId)),
            cancellationToken);

        // Active by newest ownership, then untaken sales by newest sale, then copies by newest sale (FR-9)
        var active = owned.Where(item => item.Vehicle.Status == VehicleStatus.Active)
            .OrderByDescending(item => item.Ownership.CreatedAt)
            .Select(item => VehicleCard(item.Vehicle, names));
        var sold = owned.Where(item => item.Vehicle.Status == VehicleStatus.Sold)
            .OrderByDescending(item => item.Vehicle.MarkedSoldAt)
            .Select(item => VehicleCard(item.Vehicle, names));
        var copyCards = copies.Select(copy => CopyCard(copy, names));

        return active.Concat(sold).Concat(copyCards).ToList();
    }

    /// <summary>The card of an owned vehicle.</summary>
    private static VehicleCardOutDto VehicleCard(Vehicle vehicle, ReferenceNames names) => new(
        VehicleCardKind.Vehicle,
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
        vehicle.MarkedSoldAt);

    /// <summary>The card of a sold copy; always Sold.</summary>
    private static VehicleCardOutDto CopyCard(SoldVehicleCopy copy, ReferenceNames names) => new(
        VehicleCardKind.SoldCopy,
        copy.Id,
        copy.Nickname,
        names.Make(copy.MakeId),
        copy.MakeOtherName,
        names.Model(copy.ModelId),
        copy.ModelOtherName,
        copy.ModelYear,
        new PlateDto(copy.PlateLetters, copy.PlateDigits),
        copy.Color,
        copy.ColorOtherName,
        VehicleStatus.Sold,
        copy.MarkedSoldAt);
}
