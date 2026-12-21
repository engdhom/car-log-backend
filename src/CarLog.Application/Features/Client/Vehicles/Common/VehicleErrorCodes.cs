namespace CarLog.Application.Features.Client.Vehicles.Common;

/// <summary>
/// Stable error codes of the vehicle routes; clients map them to their own text.
/// </summary>
public static class VehicleErrorCodes
{
    /// <summary>The make or model is not in the reference list, or the model is not of that make.</summary>
    public const string InvalidReference = "InvalidReference";

    /// <summary>Not the user's vehicle, deleted, or an unknown id (FR-10 rule 7).</summary>
    public const string VehicleNotFound = "VehicleNotFound";

    /// <summary>The user already has an active vehicle with this plate.</summary>
    public const string PlateAlreadyYours = "PlateAlreadyYours";

    /// <summary>The plate belongs to another account (D-62).</summary>
    public const string PlateRegisteredElsewhere = "PlateRegisteredElsewhere";

    /// <summary>The plate is sold in another account and no transfer code was sent (D-68).</summary>
    public const string TransferCodeRequired = "TransferCodeRequired";

    /// <summary>The transfer code is wrong, replaced or cancelled.</summary>
    public const string TransferCodeIncorrect = "TransferCodeIncorrect";

    /// <summary>Too many wrong transfer codes by this user for this vehicle (D-73).</summary>
    public const string TransferCodeLocked = "TransferCodeLocked";

    /// <summary>The vehicle is marked sold and cannot be changed.</summary>
    public const string VehicleSold = "VehicleSold";

    /// <summary>The vehicle is not marked sold.</summary>
    public const string VehicleNotSold = "VehicleNotSold";
}
