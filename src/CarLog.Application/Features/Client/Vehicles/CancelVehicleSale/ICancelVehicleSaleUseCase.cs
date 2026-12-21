using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.Vehicles.CancelVehicleSale.Dto;

namespace CarLog.Application.Features.Client.Vehicles.CancelVehicleSale;

/// <summary>
/// Cancels an untaken sale; the vehicle is Active again (D-66).
/// </summary>
public interface ICancelVehicleSaleUseCase : IUseCase<CancelVehicleSaleInDto, CancelVehicleSaleOutDto>;
