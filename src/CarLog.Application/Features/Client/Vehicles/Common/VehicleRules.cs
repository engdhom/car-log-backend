namespace CarLog.Application.Features.Client.Vehicles.Common;

/// <summary>
/// Fixed limits of the vehicle feature from the analyst decisions.
/// </summary>
internal static class VehicleRules
{
    /// <summary>A transfer code works for 30 days (D-74).</summary>
    public static readonly TimeSpan TransferCodeLifetime = TimeSpan.FromDays(30);

    /// <summary>Wrong transfer codes by a user for a vehicle before the lock (D-73).</summary>
    public const int MaxFailedTransferCodes = 5;

    /// <summary>The window in which wrong transfer codes are counted, and the lock length (D-73).</summary>
    public static readonly TimeSpan TransferCodeLockWindow = TimeSpan.FromMinutes(15);

    /// <summary>The oldest allowed model year (D-47).</summary>
    public const int MinModelYear = 1950;

    /// <summary>The highest allowed odometer reading in km (D-54).</summary>
    public const int MaxOdometerKm = 2_000_000;
}
