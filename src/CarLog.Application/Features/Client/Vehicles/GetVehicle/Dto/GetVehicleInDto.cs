namespace CarLog.Application.Features.Client.Vehicles.GetVehicle.Dto;

/// <summary>
/// Input of GetVehicle.
/// </summary>
/// <param name="UserId">The signed-in user, from the access token.</param>
/// <param name="VehicleId">The vehicle.</param>
public sealed record GetVehicleInDto(Guid UserId, Guid VehicleId);
