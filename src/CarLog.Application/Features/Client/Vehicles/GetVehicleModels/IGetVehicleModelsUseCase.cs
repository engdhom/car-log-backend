using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.Vehicles.Common.Dto;
using CarLog.Application.Features.Client.Vehicles.GetVehicleModels.Dto;

namespace CarLog.Application.Features.Client.Vehicles.GetVehicleModels;

/// <summary>
/// Returns the models of a make (FR-8).
/// </summary>
public interface IGetVehicleModelsUseCase : IUseCase<GetVehicleModelsInDto, IReadOnlyList<ReferenceItemDto>>;
