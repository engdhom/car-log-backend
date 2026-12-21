using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.Vehicles.DeleteSoldVehicleCopy.Dto;

namespace CarLog.Application.Features.Client.Vehicles.DeleteSoldVehicleCopy;

/// <summary>
/// Deletes the user's copy of a sold vehicle; the new owner is not affected (FR-12).
/// </summary>
public interface IDeleteSoldVehicleCopyUseCase : IUseCase<DeleteSoldVehicleCopyInDto, DeleteSoldVehicleCopyOutDto>;
