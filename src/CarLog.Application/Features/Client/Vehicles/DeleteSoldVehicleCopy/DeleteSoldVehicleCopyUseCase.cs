using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Features.Client.Vehicles.DeleteSoldVehicleCopy.Dto;

namespace CarLog.Application.Features.Client.Vehicles.DeleteSoldVehicleCopy;

/// <summary>
/// Default implementation of <see cref="IDeleteSoldVehicleCopyUseCase"/>.
/// </summary>
internal sealed class DeleteSoldVehicleCopyUseCase(ISoldVehicleCopyRepository soldVehicleCopies, IUnitOfWork unitOfWork)
    : IDeleteSoldVehicleCopyUseCase
{
    /// <inheritdoc />
    public async Task<DeleteSoldVehicleCopyOutDto> ExecuteAsync(DeleteSoldVehicleCopyInDto input, CancellationToken cancellationToken = default)
    {
        // Only the seller's own copy; the live vehicle of the new owner is never touched
        var copy = await soldVehicleCopies.GetOwnedAsync(input.CopyId, input.UserId, cancellationToken);
        if (copy is not null)
        {
            soldVehicleCopies.Remove(copy);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return new DeleteSoldVehicleCopyOutDto();
    }
}
