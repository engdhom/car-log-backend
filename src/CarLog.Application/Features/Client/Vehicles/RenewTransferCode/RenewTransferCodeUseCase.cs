using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.Vehicles.Common;
using CarLog.Application.Features.Client.Vehicles.Common.OwnedVehicleFinder;
using CarLog.Application.Features.Client.Vehicles.Common.TransferCodeIssuer;
using CarLog.Application.Features.Client.Vehicles.RenewTransferCode.Dto;
using CarLog.Domain.Enums;

namespace CarLog.Application.Features.Client.Vehicles.RenewTransferCode;

/// <summary>
/// Default implementation of <see cref="IRenewTransferCodeUseCase"/>.
/// </summary>
internal sealed class RenewTransferCodeUseCase(
    IOwnedVehicleFinder ownedVehicleFinder,
    ITransferCodeIssuer transferCodeIssuer,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IRenewTransferCodeUseCase
{
    /// <inheritdoc />
    public async Task<RenewTransferCodeOutDto> ExecuteAsync(RenewTransferCodeInDto input, CancellationToken cancellationToken = default)
    {
        var owned = await ownedVehicleFinder.GetAsync(input.VehicleId, input.UserId, cancellationToken);
        var vehicle = owned.Vehicle;

        // Only a vehicle waiting for a buyer has a code (an expired one is Active again)
        if (vehicle.Status != VehicleStatus.Sold)
        {
            throw new AppException(VehicleErrorCodes.VehicleNotSold, ErrorKind.Conflict);
        }

        // The new code replaces the old one and runs 30 days from now (D-74)
        var transferCode = await transferCodeIssuer.IssueAsync(timeProvider.GetUtcNow().UtcDateTime, cancellationToken);
        vehicle.ReplaceTransferCode(transferCode.Hash, transferCode.ExpiresAt);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new RenewTransferCodeOutDto(transferCode.Code, transferCode.ExpiresAt);
    }
}
