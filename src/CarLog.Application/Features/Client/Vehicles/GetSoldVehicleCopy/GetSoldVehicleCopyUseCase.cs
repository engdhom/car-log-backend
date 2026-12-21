using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.Vehicles.Common;
using CarLog.Application.Features.Client.Vehicles.Common.Dto;
using CarLog.Application.Features.Client.Vehicles.Common.VehicleReader;
using CarLog.Application.Features.Client.Vehicles.GetSoldVehicleCopy.Dto;

namespace CarLog.Application.Features.Client.Vehicles.GetSoldVehicleCopy;

/// <summary>
/// Default implementation of <see cref="IGetSoldVehicleCopyUseCase"/>.
/// </summary>
internal sealed class GetSoldVehicleCopyUseCase(ISoldVehicleCopyRepository soldVehicleCopies, IVehicleReader vehicleReader)
    : IGetSoldVehicleCopyUseCase
{
    /// <inheritdoc />
    public async Task<SoldVehicleCopyOutDto> ExecuteAsync(GetSoldVehicleCopyInDto input, CancellationToken cancellationToken = default)
    {
        // Another user's, deleted or unknown all look the same
        var copy = await soldVehicleCopies.GetOwnedAsync(input.CopyId, input.UserId, cancellationToken)
            ?? throw new AppException(VehicleErrorCodes.VehicleNotFound, ErrorKind.NotFound);

        // Names of the make and model, then the copy as it was
        var names = await vehicleReader.LoadNamesAsync([copy.MakeId], [copy.ModelId], cancellationToken);

        return new SoldVehicleCopyOutDto(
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
            copy.Vin,
            copy.OdometerKm,
            copy.EngineType,
            copy.FuelGrade,
            copy.MarkedSoldAt);
    }
}
