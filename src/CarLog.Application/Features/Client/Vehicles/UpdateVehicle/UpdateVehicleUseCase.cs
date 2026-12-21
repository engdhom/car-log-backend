using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.Vehicles.Common;
using CarLog.Application.Features.Client.Vehicles.Common.Dto;
using CarLog.Application.Features.Client.Vehicles.Common.OwnedVehicleFinder;
using CarLog.Application.Features.Client.Vehicles.Common.VehicleFormPreparer;
using CarLog.Application.Features.Client.Vehicles.Common.VehicleReader;
using CarLog.Application.Features.Client.Vehicles.UpdateVehicle.Dto;
using CarLog.Domain.Enums;

namespace CarLog.Application.Features.Client.Vehicles.UpdateVehicle;

/// <summary>
/// Default implementation of <see cref="IUpdateVehicleUseCase"/>.
/// </summary>
internal sealed class UpdateVehicleUseCase(
    IOwnedVehicleFinder ownedVehicleFinder,
    IVehicleFormPreparer formPreparer,
    IVehicleRepository vehicles,
    IVehicleOwnershipRepository ownerships,
    IVehicleReader vehicleReader,
    IUnitOfWork unitOfWork) : IUpdateVehicleUseCase
{
    /// <inheritdoc />
    public async Task<VehicleDetailsOutDto> ExecuteAsync(UpdateVehicleInDto input, CancellationToken cancellationToken = default)
    {
        var owned = await ownedVehicleFinder.GetAsync(input.VehicleId, input.UserId, cancellationToken);
        var vehicle = owned.Vehicle;

        // A sold vehicle cannot be edited
        if (vehicle.Status == VehicleStatus.Sold)
        {
            throw new AppException(VehicleErrorCodes.VehicleSold, ErrorKind.Conflict);
        }

        var form = await formPreparer.PrepareAsync(input, transferCode: null, cancellationToken);

        // A new plate must not belong to another vehicle, active or sold (D-62)
        var plateChanged = form.PlateLetters != vehicle.PlateLetters || form.PlateDigits != vehicle.PlateDigits;
        if (plateChanged && await vehicles.GetByPlateAsync(form.PlateLetters, form.PlateDigits, cancellationToken) is { } other)
        {
            var otherOwnership = await ownerships.GetCurrentAsync(other.Id, cancellationToken);
            throw new AppException(
                otherOwnership?.OwnerUserId == input.UserId ? VehicleErrorCodes.PlateAlreadyYours : VehicleErrorCodes.PlateRegisteredElsewhere,
                ErrorKind.Conflict);
        }

        // Every field replaces the stored one; last save wins (D-59)
        vehicle.Update(form.ToData());
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return await vehicleReader.ReadDetailsAsync(owned, transferCodeExpiredNotice: false, cancellationToken);
    }
}
