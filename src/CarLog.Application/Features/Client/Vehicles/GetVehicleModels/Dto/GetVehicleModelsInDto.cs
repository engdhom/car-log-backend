namespace CarLog.Application.Features.Client.Vehicles.GetVehicleModels.Dto;

/// <summary>
/// Input of GetVehicleModels.
/// </summary>
/// <param name="MakeId">The make.</param>
public sealed record GetVehicleModelsInDto(Guid MakeId);
