namespace CarLog.Application.Common.Enums;

/// <summary>
/// What a card in "My vehicles" opens (FR-9).
/// </summary>
public enum VehicleCardKind
{
    /// <summary>A vehicle the user owns.</summary>
    Vehicle,

    /// <summary>The user's read-only copy of a vehicle they sold.</summary>
    SoldCopy
}
