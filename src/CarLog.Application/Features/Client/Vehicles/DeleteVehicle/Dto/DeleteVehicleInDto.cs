namespace CarLog.Application.Features.Client.Vehicles.DeleteVehicle.Dto;

/// <summary>
/// Input of DeleteVehicle.
/// </summary>
/// <param name="UserId">The signed-in user, from the access token.</param>
/// <param name="VehicleId">The vehicle.</param>
public sealed record DeleteVehicleInDto(Guid UserId, Guid VehicleId);
