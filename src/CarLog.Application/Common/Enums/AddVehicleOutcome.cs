namespace CarLog.Application.Common.Enums;

/// <summary>
/// What adding a vehicle did (FR-8, FR-14).
/// </summary>
public enum AddVehicleOutcome
{
    /// <summary>A new vehicle was added.</summary>
    Created,

    /// <summary>The plate was the user's own untaken sale; the sale was cancelled and the saved details stay (D-66).</summary>
    SaleCancelled,

    /// <summary>The transfer code was right; the vehicle moved with its saved details (D-67, D-68).</summary>
    Transferred
}
