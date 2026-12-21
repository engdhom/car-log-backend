using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.Vehicles.Common;
using CarLog.Application.Features.Client.Vehicles.Common.OwnedVehicleFinder;
using CarLog.Application.Features.Client.Vehicles.Common.TransferCodeIssuer;
using CarLog.Application.Features.Client.Vehicles.MarkVehicleSold.Dto;
using CarLog.Domain.Enums;

namespace CarLog.Application.Features.Client.Vehicles.MarkVehicleSold;

/// <summary>
/// Default implementation of <see cref="IMarkVehicleSoldUseCase"/>.
/// </summary>
internal sealed class MarkVehicleSoldUseCase(
    IOwnedVehicleFinder ownedVehicleFinder,
    ITransferCodeIssuer transferCodeIssuer,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IMarkVehicleSoldUseCase
{
    /// <inheritdoc />
    public async Task<MarkVehicleSoldOutDto> ExecuteAsync(MarkVehicleSoldInDto input, CancellationToken cancellationToken = default)
    {
        var owned = await ownedVehicleFinder.GetAsync(input.VehicleId, input.UserId, cancellationToken);
        var vehicle = owned.Vehicle;

        // Already waiting for a buyer
        if (vehicle.Status == VehicleStatus.Sold)
        {
            throw new AppException(VehicleErrorCodes.VehicleSold, ErrorKind.Conflict);
        }

        // New code; the seller's ownership stays open until the buyer takes it
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var transferCode = await transferCodeIssuer.IssueAsync(now, cancellationToken);
        vehicle.MarkSold(transferCode.Hash, transferCode.ExpiresAt, now);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new MarkVehicleSoldOutDto(now, transferCode.Code, transferCode.ExpiresAt);
    }
}
