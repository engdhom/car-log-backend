namespace CarLog.Application.Features.Client.Vehicles.GetSoldVehicleCopy.Dto;

/// <summary>
/// Input of GetSoldVehicleCopy.
/// </summary>
/// <param name="UserId">The signed-in user, from the access token.</param>
/// <param name="CopyId">The copy.</param>
public sealed record GetSoldVehicleCopyInDto(Guid UserId, Guid CopyId);
