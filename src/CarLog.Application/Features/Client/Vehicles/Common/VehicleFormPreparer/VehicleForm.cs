using CarLog.Domain.Enums;
using CarLog.Domain.ValueObjects;

namespace CarLog.Application.Features.Client.Vehicles.Common.VehicleFormPreparer;

/// <summary>
/// The vehicle form after normalisation; property names match the JSON fields for the error list.
/// </summary>
/// <param name="MakeId">The make from the list.</param>
/// <param name="MakeOtherName">The written make.</param>
/// <param name="ModelId">The model from the list.</param>
/// <param name="ModelOtherName">The written model.</param>
/// <param name="ModelYear">The model year.</param>
/// <param name="PlateLetters">The plate letters in Arabic without spaces.</param>
/// <param name="PlateDigits">The plate digits without leading zeros ("0" when only zeros were sent).</param>
/// <param name="Color">The colour.</param>
/// <param name="ColorOtherName">The written colour, kept only with Other.</param>
/// <param name="Nickname">The short name.</param>
/// <param name="Vin">The chassis number in upper case.</param>
/// <param name="OdometerKm">The odometer reading.</param>
/// <param name="EngineType">The engine type.</param>
/// <param name="FuelGrade">The petrol grade.</param>
/// <param name="TransferCode">The transfer code with Western digits, adding only.</param>
internal sealed record VehicleForm(
    Guid? MakeId,
    string? MakeOtherName,
    Guid? ModelId,
    string? ModelOtherName,
    int ModelYear,
    string PlateLetters,
    string PlateDigits,
    VehicleColor? Color,
    string? ColorOtherName,
    string? Nickname,
    string? Vin,
    int? OdometerKm,
    EngineType? EngineType,
    FuelGrade? FuelGrade,
    string? TransferCode)
{
    /// <summary>The validated details for the entity.</summary>
    public VehicleData ToData() => new(
        MakeId,
        MakeOtherName,
        ModelId,
        ModelOtherName,
        (short)ModelYear,
        PlateLetters,
        PlateDigits,
        Color,
        ColorOtherName,
        Nickname,
        Vin,
        OdometerKm,
        EngineType,
        FuelGrade);
}
