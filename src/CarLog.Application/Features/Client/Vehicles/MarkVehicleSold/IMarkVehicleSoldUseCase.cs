using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.Vehicles.MarkVehicleSold.Dto;

namespace CarLog.Application.Features.Client.Vehicles.MarkVehicleSold;

/// <summary>
/// Marks a vehicle sold and returns its transfer code once (FR-14, D-76).
/// </summary>
public interface IMarkVehicleSoldUseCase : IUseCase<MarkVehicleSoldInDto, MarkVehicleSoldOutDto>;
