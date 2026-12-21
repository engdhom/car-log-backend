namespace CarLog.Application.Features.Client.Vehicles.GetVehicles.Dto;

/// <summary>
/// Input of GetVehicles.
/// </summary>
/// <param name="UserId">The signed-in user, from the access token.</param>
public sealed record GetVehiclesInDto(Guid UserId);
