using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLog.Infrastructure.Persistence.Configurations;

/// <summary>
/// The vehicle detail rules shared by Vehicles and SoldVehicleCopies: same column types and the same checks,
/// each named after its own table (database/entities/vehicles/SoldVehicleCopy.md).
/// </summary>
internal static class VehicleDetailsConventions
{
    /// <summary>Exact letter-by-letter comparison for the normalised plate letters.</summary>
    public const string PlateLettersCollation = "Arabic_100_BIN2";

    /// <summary>Adds the checks on the detail columns, with the table name in each constraint name.</summary>
    public static void HasVehicleDetailsChecks(this TableBuilder table, string tableName)
    {
        // Make and model: from the list or written, exactly one; an "Other" make has a written model (D-46)
        table.HasCheckConstraint($"CK_{tableName}_Make_OneOf",
            "([MakeId] IS NOT NULL AND [MakeOtherName] IS NULL) OR ([MakeId] IS NULL AND [MakeOtherName] IS NOT NULL)");
        table.HasCheckConstraint($"CK_{tableName}_Model_OneOf",
            "([ModelId] IS NOT NULL AND [ModelOtherName] IS NULL) OR ([ModelId] IS NULL AND [ModelOtherName] IS NOT NULL)");
        table.HasCheckConstraint($"CK_{tableName}_OtherMake_HasOtherModel", "[MakeOtherName] IS NULL OR [ModelId] IS NULL");
        table.HasCheckConstraint($"CK_{tableName}_MakeOtherName_Length", "[MakeOtherName] IS NULL OR LEN(TRIM([MakeOtherName])) >= 2");
        table.HasCheckConstraint($"CK_{tableName}_ModelOtherName_NotEmpty", "[ModelOtherName] IS NULL OR LEN(TRIM([ModelOtherName])) >= 1");

        // Saudi plate: the 17 letters, 1 to 4 digits without a leading zero (D-48, D-69)
        table.HasCheckConstraint($"CK_{tableName}_PlateLetters_Format",
            "LEN([PlateLetters]) BETWEEN 1 AND 3 AND [PlateLetters] NOT LIKE N'%[^ابحدرسصطعقكلمنهوى]%'");
        table.HasCheckConstraint($"CK_{tableName}_PlateDigits_Format",
            "LEN([PlateDigits]) BETWEEN 1 AND 4 AND [PlateDigits] NOT LIKE '%[^0-9]%' AND [PlateDigits] NOT LIKE '0%'");

        // Colour, nickname, chassis number, odometer (D-50, D-51, D-53, D-54)
        table.HasCheckConstraint($"CK_{tableName}_Color",
            "[Color] IS NULL OR [Color] IN ('White','Black','Silver','Grey','Red','Blue','Green','Brown','Beige','Gold','Yellow','Orange','Other')");
        table.HasCheckConstraint($"CK_{tableName}_ColorOther_Consistent",
            "([Color] = 'Other' AND [ColorOtherName] IS NOT NULL) OR (([Color] IS NULL OR [Color] <> 'Other') AND [ColorOtherName] IS NULL)");
        table.HasCheckConstraint($"CK_{tableName}_ColorOtherName_Length", "[ColorOtherName] IS NULL OR LEN(TRIM([ColorOtherName])) >= 2");
        table.HasCheckConstraint($"CK_{tableName}_Nickname_NotEmpty", "[Nickname] IS NULL OR LEN(TRIM([Nickname])) >= 1");
        table.HasCheckConstraint($"CK_{tableName}_Vin_Format",
            "[Vin] IS NULL OR (LEN([Vin]) = 17 AND [Vin] NOT LIKE '%[^A-HJ-NPR-Z0-9]%' COLLATE Latin1_General_BIN)");
        table.HasCheckConstraint($"CK_{tableName}_OdometerKm_Range", "[OdometerKm] IS NULL OR [OdometerKm] BETWEEN 0 AND 2000000");

        // Engine and fuel; fuel only for petrol or hybrid (D-55)
        table.HasCheckConstraint($"CK_{tableName}_EngineType", "[EngineType] IS NULL OR [EngineType] IN ('Petrol','Diesel','Hybrid','Electric')");
        table.HasCheckConstraint($"CK_{tableName}_FuelGrade", "[FuelGrade] IS NULL OR [FuelGrade] IN ('Octane91','Octane95')");
        table.HasCheckConstraint($"CK_{tableName}_FuelGrade_RequiresPetrolOrHybrid", "[FuelGrade] IS NULL OR [EngineType] IN ('Petrol','Hybrid')");
    }
}
