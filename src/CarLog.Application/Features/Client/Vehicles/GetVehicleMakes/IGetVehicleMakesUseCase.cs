using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.Vehicles.Common.Dto;
using CarLog.Application.Features.Client.Vehicles.GetVehicleMakes.Dto;

namespace CarLog.Application.Features.Client.Vehicles.GetVehicleMakes;

/// <summary>
/// Returns the vehicle makes reference list (FR-8, D-46).
/// </summary>
public interface IGetVehicleMakesUseCase : IUseCase<GetVehicleMakesInDto, IReadOnlyList<ReferenceItemDto>>;
