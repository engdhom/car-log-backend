using CarLog.Application.Common.Enums;

namespace CarLog.Application.Features.Client.Vehicles.AddVehicle.Dto;

/// <summary>
/// Result of adding a vehicle.
/// </summary>
/// <param name="VehicleId">The vehicle now owned by the user.</param>
/// <param name="Outcome">Created, SaleCancelled or Transferred.</param>
public sealed record AddVehicleOutDto(Guid VehicleId, AddVehicleOutcome Outcome);
