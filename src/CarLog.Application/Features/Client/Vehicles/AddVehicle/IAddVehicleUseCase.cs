using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.Vehicles.AddVehicle.Dto;

namespace CarLog.Application.Features.Client.Vehicles.AddVehicle;

/// <summary>
/// Adds a vehicle, cancels the user's own untaken sale, or takes over a sold vehicle (FR-8, FR-14).
/// </summary>
public interface IAddVehicleUseCase : IUseCase<AddVehicleInDto, AddVehicleOutDto>;
