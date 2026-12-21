using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Features.Client.Vehicles.DeleteVehicle.Dto;
using CarLog.Domain.Enums;

namespace CarLog.Application.Features.Client.Vehicles.DeleteVehicle;

/// <summary>
/// Default implementation of <see cref="IDeleteVehicleUseCase"/>.
/// </summary>
internal sealed class DeleteVehicleUseCase(
    IVehicleOwnershipRepository ownerships,
    IVehicleRepository vehicles,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IDeleteVehicleUseCase
{
    /// <inheritdoc />
    public async Task<DeleteVehicleOutDto> ExecuteAsync(DeleteVehicleInDto input, CancellationToken cancellationToken = default)
    {
        // Not the user's or already deleted: nothing to do and nothing revealed
        var owned = await ownerships.GetOwnedAsync(input.VehicleId, input.UserId, cancellationToken);
        if (owned is null)
        {
            return new DeleteVehicleOutDto();
        }

        // An untaken sale is cancelled, the ownership ends and the vehicle is soft deleted, freeing the plate (FR-12 rule 6)
        if (owned.Vehicle.Status == VehicleStatus.Sold)
        {
            owned.Vehicle.CancelSale();
        }

        owned.Ownership.End(VehicleOwnershipEndReason.Deleted, timeProvider.GetUtcNow().UtcDateTime);
        vehicles.Remove(owned.Vehicle);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new DeleteVehicleOutDto();
    }
}
