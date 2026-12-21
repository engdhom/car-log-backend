using CarLog.Application.Features.Client.Vehicles.Common;
using CarLog.Application.Features.Client.Vehicles.Common.Dto;
using CarLog.Domain.Enums;

namespace CarLog.Application.Features.Client.Vehicles.AddVehicle.Dto;

/// <summary>
/// Input for adding a vehicle, or taking over a sold one with its transfer code (FR-8, FR-14).
/// </summary>
/// <param name="UserId">The signed-in user, from the access token.</param>
/// <param name="MakeId">The make from the list, or null with makeOtherName.</param>
/// <param name="MakeOtherName">The written make ("Other").</param>
/// <param name="ModelId">The model from the list, or null with modelOtherName.</param>
/// <param name="ModelOtherName">The written model.</param>
/// <param name="ModelYear">The model year.</param>
/// <param name="Plate">The Saudi plate.</param>
/// <param name="Color">The colour, or null.</param>
/// <param name="ColorOtherName">The written colour, used only with Other.</param>
/// <param name="Nickname">The short name, or null or empty.</param>
/// <param name="Vin">The chassis number, or null or empty.</param>
/// <param name="OdometerKm">The odometer reading in km, or null.</param>
/// <param name="EngineType">The engine type, or null.</param>
/// <param name="FuelGrade">The petrol grade, or null.</param>
/// <param name="TransferCode">The seller's 8-digit transfer code, or null.</param>
public sealed record AddVehicleInDto(
    Guid UserId,
    Guid? MakeId,
    string? MakeOtherName,
    Guid? ModelId,
    string? ModelOtherName,
    int ModelYear,
    PlateDto? Plate,
    VehicleColor? Color,
    string? ColorOtherName,
    string? Nickname,
    string? Vin,
    int? OdometerKm,
    EngineType? EngineType,
    FuelGrade? FuelGrade,
    string? TransferCode) : IVehicleInput;
