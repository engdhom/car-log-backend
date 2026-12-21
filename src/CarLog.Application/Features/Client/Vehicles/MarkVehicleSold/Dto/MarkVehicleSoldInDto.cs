namespace CarLog.Application.Features.Client.Vehicles.MarkVehicleSold.Dto;

/// <summary>
/// Input of MarkVehicleSold.
/// </summary>
/// <param name="UserId">The signed-in user, from the access token.</param>
/// <param name="VehicleId">The vehicle.</param>
public sealed record MarkVehicleSoldInDto(Guid UserId, Guid VehicleId);
