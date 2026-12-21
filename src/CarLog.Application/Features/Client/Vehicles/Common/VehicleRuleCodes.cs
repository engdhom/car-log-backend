namespace CarLog.Application.Features.Client.Vehicles.Common;

/// <summary>
/// Rule codes of the vehicle form, returned per field in a ValidationFailed response.
/// </summary>
public static class VehicleRuleCodes
{
    /// <summary>Neither or both of makeId and makeOtherName were sent.</summary>
    public const string MakeRequired = "MakeRequired";

    /// <summary>The written make is not 2 to 50 characters.</summary>
    public const string MakeOtherNameLength = "MakeOtherNameLength";

    /// <summary>Neither or both of modelId and modelOtherName were sent.</summary>
    public const string ModelRequired = "ModelRequired";

    /// <summary>The written model is not 1 to 50 characters.</summary>
    public const string ModelOtherNameLength = "ModelOtherNameLength";

    /// <summary>The model year is not from 1950 to next year (D-47).</summary>
    public const string ModelYearRange = "ModelYearRange";

    /// <summary>The plate letters are empty.</summary>
    public const string PlateLettersRequired = "PlateLettersRequired";

    /// <summary>The plate letters are not 1 to 3 of the 17 Saudi plate letters.</summary>
    public const string PlateLettersInvalid = "PlateLettersInvalid";

    /// <summary>The plate digits are empty.</summary>
    public const string PlateDigitsRequired = "PlateDigitsRequired";

    /// <summary>The plate digits are not 1 to 4 digits.</summary>
    public const string PlateDigitsInvalid = "PlateDigitsInvalid";

    /// <summary>The plate digits are only zeros (D-69).</summary>
    public const string PlateDigitsAllZeros = "PlateDigitsAllZeros";

    /// <summary>The written colour is not 2 to 30 characters.</summary>
    public const string ColorOtherNameLength = "ColorOtherNameLength";

    /// <summary>The nickname is longer than 30 characters.</summary>
    public const string NicknameLength = "NicknameLength";

    /// <summary>The chassis number is not 17 characters.</summary>
    public const string VinLength = "VinLength";

    /// <summary>The chassis number has a character other than A-Z and 0-9, or I, O or Q.</summary>
    public const string VinForbiddenLetters = "VinForbiddenLetters";

    /// <summary>The odometer is not from 0 to 2,000,000 km.</summary>
    public const string OdometerRange = "OdometerRange";

    /// <summary>A fuel grade was sent for an engine that is not petrol or hybrid.</summary>
    public const string FuelGradeNotAllowed = "FuelGradeNotAllowed";

    /// <summary>The transfer code is not 8 digits.</summary>
    public const string TransferCodeFormat = "TransferCodeFormat";
}
