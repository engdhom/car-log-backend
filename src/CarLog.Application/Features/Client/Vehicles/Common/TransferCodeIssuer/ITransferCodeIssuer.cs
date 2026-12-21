namespace CarLog.Application.Features.Client.Vehicles.Common.TransferCodeIssuer;

/// <summary>
/// Makes a new transfer code that no valid code already uses (FR-14).
/// </summary>
internal interface ITransferCodeIssuer
{
    /// <summary>Returns a unique code valid for 30 days from now.</summary>
    Task<IssuedTransferCode> IssueAsync(DateTime now, CancellationToken cancellationToken = default);
}
