using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.Vehicles.Common.Dto;
using CarLog.Application.Features.Client.Vehicles.UpdateVehicle.Dto;

namespace CarLog.Application.Features.Client.Vehicles.UpdateVehicle;

/// <summary>
/// Replaces the details of an active vehicle the user owns (FR-11).
/// </summary>
public interface IUpdateVehicleUseCase : IUseCase<UpdateVehicleInDto, VehicleDetailsOutDto>;
