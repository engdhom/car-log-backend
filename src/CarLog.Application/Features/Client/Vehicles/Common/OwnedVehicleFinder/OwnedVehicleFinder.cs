using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Common.Errors;

namespace CarLog.Application.Features.Client.Vehicles.Common.OwnedVehicleFinder;

/// <summary>
/// Default implementation of <see cref="IOwnedVehicleFinder"/>.
/// </summary>
internal sealed class OwnedVehicleFinder(IVehicleOwnershipRepository ownerships, IUnitOfWork unitOfWork, TimeProvider timeProvider)
    : IOwnedVehicleFinder
{
    /// <inheritdoc />
    public async Task<OwnedVehicle> GetAsync(Guid vehicleId, Guid userId, CancellationToken cancellationToken = default)
    {
        // Another user's, deleted or unknown all look the same (FR-10 rule 7)
        var owned = await ownerships.GetOwnedAsync(vehicleId, userId, cancellationToken)
            ?? throw new AppException(VehicleErrorCodes.VehicleNotFound, ErrorKind.NotFound);

        // An untaken sale whose code expired returns to Active before anything else (D-74)
        if (owned.Vehicle.ExpireSaleIfDue(timeProvider.GetUtcNow().UtcDateTime))
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return owned;
    }
}
