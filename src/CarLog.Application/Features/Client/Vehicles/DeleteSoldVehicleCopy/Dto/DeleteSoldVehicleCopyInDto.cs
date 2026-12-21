namespace CarLog.Application.Features.Client.Vehicles.DeleteSoldVehicleCopy.Dto;

/// <summary>
/// Input of DeleteSoldVehicleCopy.
/// </summary>
/// <param name="UserId">The signed-in user, from the access token.</param>
/// <param name="CopyId">The copy.</param>
public sealed record DeleteSoldVehicleCopyInDto(Guid UserId, Guid CopyId);
