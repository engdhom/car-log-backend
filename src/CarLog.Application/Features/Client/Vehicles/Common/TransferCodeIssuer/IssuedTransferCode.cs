namespace CarLog.Application.Features.Client.Vehicles.Common.TransferCodeIssuer;

/// <summary>
/// A new transfer code; the plain code goes to the seller once, only the hash is saved (D-76).
/// </summary>
/// <param name="Code">The 8-digit code.</param>
/// <param name="Hash">The keyed hash of the code.</param>
/// <param name="ExpiresAt">When the code stops working (UTC).</param>
internal sealed record IssuedTransferCode(string Code, string Hash, DateTime ExpiresAt);
