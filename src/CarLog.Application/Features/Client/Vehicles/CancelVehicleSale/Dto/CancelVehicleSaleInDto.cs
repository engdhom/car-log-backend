namespace CarLog.Application.Features.Client.Vehicles.CancelVehicleSale.Dto;

/// <summary>
/// Input of CancelVehicleSale.
/// </summary>
/// <param name="UserId">The signed-in user, from the access token.</param>
/// <param name="VehicleId">The vehicle.</param>
public sealed record CancelVehicleSaleInDto(Guid UserId, Guid VehicleId);
