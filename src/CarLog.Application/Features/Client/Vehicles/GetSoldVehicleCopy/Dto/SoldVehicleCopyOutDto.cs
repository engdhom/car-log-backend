using CarLog.Application.Features.Client.Vehicles.Common.Dto;
using CarLog.Domain.Enums;

namespace CarLog.Application.Features.Client.Vehicles.GetSoldVehicleCopy.Dto;

/// <summary>
/// The seller's read-only copy as it was on the sale day; nothing about the buyer (D-65, D-67).
/// </summary>
/// <param name="Id">The copy id.</param>
/// <param name="Nickname">The seller's short name, or null.</param>
/// <param name="Make">The make from the list, or null.</param>
/// <param name="MakeOtherName">The written make.</param>
/// <param name="Model">The model from the list, or null.</param>
/// <param name="ModelOtherName">The written model.</param>
/// <param name="ModelYear">The model year.</param>
/// <param name="Plate">The plate.</param>
/// <param name="Color">The colour, or null.</param>
/// <param name="ColorOtherName">The written colour with Other.</param>
/// <param name="Vin">The chassis number, or null.</param>
/// <param name="OdometerKm">The odometer reading on the sale day, or null.</param>
/// <param name="EngineType">The engine type, or null.</param>
/// <param name="FuelGrade">The petrol grade, or null.</param>
/// <param name="MarkedSoldAt">When the seller marked it sold.</param>
public sealed record SoldVehicleCopyOutDto(
    Guid Id,
    string? Nickname,
    ReferenceItemDto? Make,
    string? MakeOtherName,
    ReferenceItemDto? Model,
    string? ModelOtherName,
    int ModelYear,
    PlateDto Plate,
    VehicleColor? Color,
    string? ColorOtherName,
    string? Vin,
    int? OdometerKm,
    EngineType? EngineType,
    FuelGrade? FuelGrade,
    DateTime MarkedSoldAt);
