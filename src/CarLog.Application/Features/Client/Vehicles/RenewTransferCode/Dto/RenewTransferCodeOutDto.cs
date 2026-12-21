namespace CarLog.Application.Features.Client.Vehicles.RenewTransferCode.Dto;

/// <summary>
/// Result of RenewTransferCode.
/// </summary>
/// <param name="TransferCode">The new 8-digit code; returned only now (D-76).</param>
/// <param name="TransferCodeExpiresAt">When the code expires (UTC).</param>
public sealed record RenewTransferCodeOutDto(string TransferCode, DateTime TransferCodeExpiresAt);
