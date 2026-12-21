using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.Vehicles.Common;
using CarLog.Application.Features.Client.Vehicles.Common.OwnedVehicleFinder;
using CarLog.Application.Features.Client.Vehicles.CancelVehicleSale.Dto;
using CarLog.Domain.Enums;

namespace CarLog.Application.Features.Client.Vehicles.CancelVehicleSale;

/// <summary>
/// Default implementation of <see cref="ICancelVehicleSaleUseCase"/>.
/// </summary>
internal sealed class CancelVehicleSaleUseCase(IOwnedVehicleFinder ownedVehicleFinder, IUnitOfWork unitOfWork) : ICancelVehicleSaleUseCase
{
    /// <inheritdoc />
    public async Task<CancelVehicleSaleOutDto> ExecuteAsync(CancelVehicleSaleInDto input, CancellationToken cancellationToken = default)
    {
        var owned = await ownedVehicleFinder.GetAsync(input.VehicleId, input.UserId, cancellationToken);

        // Nothing to cancel on an active vehicle
        if (owned.Vehicle.Status != VehicleStatus.Sold)
        {
            throw new AppException(VehicleErrorCodes.VehicleNotSold, ErrorKind.Conflict);
        }

        // Active again; the code stops working at once (D-66)
        owned.Vehicle.CancelSale();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new CancelVehicleSaleOutDto();
    }
}
