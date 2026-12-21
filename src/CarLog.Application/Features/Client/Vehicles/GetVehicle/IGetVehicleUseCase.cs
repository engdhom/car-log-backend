using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.Vehicles.Common.Dto;
using CarLog.Application.Features.Client.Vehicles.GetVehicle.Dto;

namespace CarLog.Application.Features.Client.Vehicles.GetVehicle;

/// <summary>
/// Returns a vehicle the user owns (FR-10).
/// </summary>
public interface IGetVehicleUseCase : IUseCase<GetVehicleInDto, VehicleDetailsOutDto>;
