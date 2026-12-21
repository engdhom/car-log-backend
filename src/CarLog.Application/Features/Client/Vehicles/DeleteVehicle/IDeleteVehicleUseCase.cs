using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.Vehicles.DeleteVehicle.Dto;

namespace CarLog.Application.Features.Client.Vehicles.DeleteVehicle;

/// <summary>
/// Deletes a vehicle the user owns; an untaken sale is cancelled and the plate is freed (FR-12).
/// </summary>
public interface IDeleteVehicleUseCase : IUseCase<DeleteVehicleInDto, DeleteVehicleOutDto>;
