using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.Vehicles.GetVehicles.Dto;

namespace CarLog.Application.Features.Client.Vehicles.GetVehicles;

/// <summary>
/// Returns the cards of "My vehicles" (FR-9).
/// </summary>
public interface IGetVehiclesUseCase : IUseCase<GetVehiclesInDto, IReadOnlyList<VehicleCardOutDto>>;
