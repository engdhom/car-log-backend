namespace CarLog.Application.Features.Client.Vehicles.MarkVehicleSold.Dto;

/// <summary>
/// Result of MarkVehicleSold.
/// </summary>
/// <param name="MarkedSoldAt">When it was marked sold (UTC).</param>
/// <param name="TransferCode">The 8-digit code; returned only now (D-76).</param>
/// <param name="TransferCodeExpiresAt">When the code expires (UTC).</param>
public sealed record MarkVehicleSoldOutDto(DateTime MarkedSoldAt, string TransferCode, DateTime TransferCodeExpiresAt);
