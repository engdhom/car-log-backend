using CarLog.Domain.Enums;

namespace CarLog.Domain.ValueObjects;

/// <summary>
/// The editable details of a vehicle, already normalised and validated (FR-8, FR-11).
/// </summary>
/// <param name="MakeId">The make from the reference list, or null with <paramref name="MakeOtherName"/>.</param>
/// <param name="MakeOtherName">The make written by the user when it is "Other".</param>
/// <param name="ModelId">The model from the reference list, or null with <paramref name="ModelOtherName"/>.</param>
/// <param name="ModelOtherName">The model written by the user.</param>
/// <param name="ModelYear">The model year.</param>
/// <param name="PlateLetters">The plate letters in Arabic, without spaces.</param>
/// <param name="PlateDigits">The plate digits without leading zeros.</param>
/// <param name="Color">The colour, or null.</param>
/// <param name="ColorOtherName">The colour written by the user when it is Other.</param>
/// <param name="Nickname">A short name such as "Family car", or null.</param>
/// <param name="Vin">The chassis number in upper case, or null.</param>
/// <param name="OdometerKm">The odometer reading in km, or null.</param>
/// <param name="EngineType">The engine type, or null.</param>
/// <param name="FuelGrade">The petrol grade, or null.</param>
public sealed record VehicleData(
    Guid? MakeId,
    string? MakeOtherName,
    Guid? ModelId,
    string? ModelOtherName,
    short ModelYear,
    string PlateLetters,
    string PlateDigits,
    VehicleColor? Color,
    string? ColorOtherName,
    string? Nickname,
    string? Vin,
    int? OdometerKm,
    EngineType? EngineType,
    FuelGrade? FuelGrade);
