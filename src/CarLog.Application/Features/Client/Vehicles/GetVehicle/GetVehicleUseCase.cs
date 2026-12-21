using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Features.Client.Vehicles.Common.Dto;
using CarLog.Application.Features.Client.Vehicles.Common.OwnedVehicleFinder;
using CarLog.Application.Features.Client.Vehicles.Common.VehicleReader;
using CarLog.Application.Features.Client.Vehicles.GetVehicle.Dto;

namespace CarLog.Application.Features.Client.Vehicles.GetVehicle;

/// <summary>
/// Default implementation of <see cref="IGetVehicleUseCase"/>.
/// </summary>
internal sealed class GetVehicleUseCase(IOwnedVehicleFinder ownedVehicleFinder, IVehicleReader vehicleReader, IUnitOfWork unitOfWork)
    : IGetVehicleUseCase
{
    /// <inheritdoc />
    public async Task<VehicleDetailsOutDto> ExecuteAsync(GetVehicleInDto input, CancellationToken cancellationToken = default)
    {
        var owned = await ownedVehicleFinder.GetAsync(input.VehicleId, input.UserId, cancellationToken);

        // The expiry notice shows once, on the first read after the sale expired (D-74)
        var showNotice = owned.Vehicle.SaleExpiredNoticeAt is not null;
        if (showNotice)
        {
            owned.Vehicle.ClearSaleExpiredNotice();
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return await vehicleReader.ReadDetailsAsync(owned, showNotice, cancellationToken);
    }
}
