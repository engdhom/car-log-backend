using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Abstractions.Security;

namespace CarLog.Application.Features.Client.Vehicles.Common.TransferCodeIssuer;

/// <summary>
/// Default implementation of <see cref="ITransferCodeIssuer"/>.
/// </summary>
internal sealed class TransferCodeIssuer(IVehicleRepository vehicles, ISecretGenerator secretGenerator, ISecretHasher secretHasher)
    : ITransferCodeIssuer
{
    /// <summary>Tries before giving up; a clash among 100 million codes is already rare.</summary>
    private const int MaxTries = 5;

    /// <inheritdoc />
    public async Task<IssuedTransferCode> IssueAsync(DateTime now, CancellationToken cancellationToken = default)
    {
        // Draw 8 random digits until the hash is free among valid codes (UX_Vehicles_TransferCodeHash)
        for (var attempt = 0; attempt < MaxTries; attempt++)
        {
            var code = secretGenerator.GenerateOneTimeCode();
            var hash = secretHasher.Hash(code);
            if (!await vehicles.IsTransferCodeHashInUseAsync(hash, cancellationToken))
            {
                return new IssuedTransferCode(code, hash, now + VehicleRules.TransferCodeLifetime);
            }
        }

        throw new InvalidOperationException("Could not make a unique transfer code.");
    }
}
