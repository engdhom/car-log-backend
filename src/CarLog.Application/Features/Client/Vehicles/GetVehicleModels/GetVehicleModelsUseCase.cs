using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Features.Client.Vehicles.Common.Dto;
using CarLog.Application.Features.Client.Vehicles.GetVehicleModels.Dto;

namespace CarLog.Application.Features.Client.Vehicles.GetVehicleModels;

/// <summary>
/// Default implementation of <see cref="IGetVehicleModelsUseCase"/>.
/// </summary>
internal sealed class GetVehicleModelsUseCase(IVehicleReferenceRepository references) : IGetVehicleModelsUseCase
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<ReferenceItemDto>> ExecuteAsync(GetVehicleModelsInDto input, CancellationToken cancellationToken = default) =>
        // An unknown make simply has no models
        (await references.GetModelsAsync(input.MakeId, cancellationToken))
            .Select(model => new ReferenceItemDto(model.Id, model.NameAr, model.NameEn))
            .ToList();
}
