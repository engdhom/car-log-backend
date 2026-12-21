using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Features.Client.Vehicles.Common.Dto;
using CarLog.Application.Features.Client.Vehicles.GetVehicleMakes.Dto;

namespace CarLog.Application.Features.Client.Vehicles.GetVehicleMakes;

/// <summary>
/// Default implementation of <see cref="IGetVehicleMakesUseCase"/>.
/// </summary>
internal sealed class GetVehicleMakesUseCase(IVehicleReferenceRepository references) : IGetVehicleMakesUseCase
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<ReferenceItemDto>> ExecuteAsync(GetVehicleMakesInDto input, CancellationToken cancellationToken = default) =>
        // By Arabic name; "Other" is a website option, not a row
        (await references.GetMakesAsync(cancellationToken))
            .Select(make => new ReferenceItemDto(make.Id, make.NameAr, make.NameEn))
            .ToList();
}
