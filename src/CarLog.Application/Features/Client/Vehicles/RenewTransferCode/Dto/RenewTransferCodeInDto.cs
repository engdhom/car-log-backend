namespace CarLog.Application.Features.Client.Vehicles.RenewTransferCode.Dto;

/// <summary>
/// Input of RenewTransferCode.
/// </summary>
/// <param name="UserId">The signed-in user, from the access token.</param>
/// <param name="VehicleId">The vehicle.</param>
public sealed record RenewTransferCodeInDto(Guid UserId, Guid VehicleId);
