using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.Vehicles.GetSoldVehicleCopy.Dto;

namespace CarLog.Application.Features.Client.Vehicles.GetSoldVehicleCopy;

/// <summary>
/// Returns the user's read-only copy of a vehicle they sold (D-65).
/// </summary>
public interface IGetSoldVehicleCopyUseCase : IUseCase<GetSoldVehicleCopyInDto, SoldVehicleCopyOutDto>;
