using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Abstractions.Security;
using CarLog.Application.Common.Enums;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.Vehicles.AddVehicle.Dto;
using CarLog.Application.Features.Client.Vehicles.Common;
using CarLog.Application.Features.Client.Vehicles.Common.VehicleFormPreparer;
using CarLog.Domain.Entities;
using CarLog.Domain.Enums;

namespace CarLog.Application.Features.Client.Vehicles.AddVehicle;

/// <summary>
/// Default implementation of <see cref="IAddVehicleUseCase"/>.
/// </summary>
internal sealed class AddVehicleUseCase(
    IVehicleFormPreparer formPreparer,
    IVehicleRepository vehicles,
    IVehicleOwnershipRepository ownerships,
    ISoldVehicleCopyRepository soldVehicleCopies,
    ITransferCodeFailedAttemptRepository failedAttempts,
    IUnitOfWork unitOfWork,
    ISecretHasher secretHasher,
    TimeProvider timeProvider) : IAddVehicleUseCase
{
    /// <inheritdoc />
    public async Task<AddVehicleOutDto> ExecuteAsync(AddVehicleInDto input, CancellationToken cancellationToken = default)
    {
        var form = formPreparer.Normalize(input, input.TransferCode);
        var now = timeProvider.GetUtcNow().UtcDateTime;

        // Plate first (D-78): a valid plate is looked up before any other field is checked
        Vehicle? vehicle = null;
        VehicleOwnership? currentOwnership = null;
        if (await formPreparer.HasValidPlateAsync(form, cancellationToken))
        {
            vehicle = await vehicles.GetByPlateAsync(form.PlateLetters, form.PlateDigits, cancellationToken);
            if (vehicle is not null)
            {
                // An expired sale returns to the seller first, so its plate is simply taken (D-74)
                if (vehicle.ExpireSaleIfDue(now))
                {
                    await unitOfWork.SaveChangesAsync(cancellationToken);
                }

                currentOwnership = await ownerships.GetCurrentAsync(vehicle.Id, cancellationToken)
                    ?? throw new InvalidOperationException($"Vehicle {vehicle.Id} has no current owner.");

                // Sold in another account: the buyer gives only the code and an optional nickname (D-68, D-78)
                if (vehicle.Status == VehicleStatus.Sold && currentOwnership.OwnerUserId != input.UserId)
                {
                    if (form.TransferCode is null)
                    {
                        throw new AppException(VehicleErrorCodes.TransferCodeRequired, ErrorKind.Conflict);
                    }

                    await formPreparer.ValidateTransferStepAsync(form, cancellationToken);

                    return await TakeOverWithCodeAsync(input.UserId, vehicle, currentOwnership, form, now, cancellationToken);
                }
            }
        }

        // Every other case checks every field and the reference lists, as usual
        form = await formPreparer.PrepareAsync(input, input.TransferCode, cancellationToken);

        // A free plate is a new vehicle
        if (vehicle is null || currentOwnership is null)
        {
            return await CreateAsync(input.UserId, form, cancellationToken);
        }

        // The user's own plate: refused while active, an untaken sale is cancelled (D-66)
        if (currentOwnership.OwnerUserId == input.UserId)
        {
            return await ReclaimOwnSaleAsync(vehicle, cancellationToken);
        }

        // Active in another account (D-62)
        throw new AppException(VehicleErrorCodes.PlateRegisteredElsewhere, ErrorKind.Conflict);
    }

    /// <summary>Adds a new vehicle with the user as its first owner, in one save.</summary>
    private async Task<AddVehicleOutDto> CreateAsync(Guid userId, VehicleForm form, CancellationToken cancellationToken)
    {
        var vehicle = Vehicle.Create(form.ToData());
        await vehicles.AddAsync(vehicle, cancellationToken);
        await ownerships.AddAsync(VehicleOwnership.Start(vehicle.Id, userId), cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AddVehicleOutDto(vehicle.Id, AddVehicleOutcome.Created);
    }

    /// <summary>The user typed a plate they already own; the form values are not used.</summary>
    private async Task<AddVehicleOutDto> ReclaimOwnSaleAsync(Vehicle vehicle, CancellationToken cancellationToken)
    {
        if (vehicle.Status == VehicleStatus.Active)
        {
            throw new AppException(VehicleErrorCodes.PlateAlreadyYours, ErrorKind.Conflict);
        }

        vehicle.CancelSale();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AddVehicleOutDto(vehicle.Id, AddVehicleOutcome.SaleCancelled);
    }

    /// <summary>
    /// Checks the code and moves the vehicle in one transaction, under a lock on this user and vehicle,
    /// so parallel attempts are counted one after another and never pass the limit of 5 (D-73).
    /// A refusal is thrown after the commit, so the recorded wrong attempt is kept.
    /// </summary>
    private async Task<AddVehicleOutDto> TakeOverWithCodeAsync(
        Guid buyerUserId,
        Vehicle vehicle,
        VehicleOwnership sellerOwnership,
        VehicleForm form,
        DateTime now,
        CancellationToken cancellationToken)
    {
        AppException? refusal = null;
        try
        {
            await unitOfWork.ExecuteInTransactionAsync(async transactionToken =>
            {
                await unitOfWork.AcquireExclusiveLockAsync($"TransferCode:{buyerUserId}:{vehicle.Id}", transactionToken);

                refusal = await CheckTransferCodeAsync(buyerUserId, vehicle, form.TransferCode!, now, transactionToken);
                if (refusal is null)
                {
                    await TransferAsync(buyerUserId, vehicle, sellerOwnership, form.Nickname, now, transactionToken);
                }
            }, cancellationToken);
        }
        catch (AppException exception) when (exception.Code == CommonErrorCodes.ConcurrencyConflict)
        {
            // Another buyer with the right code was first (FR-14)
            throw new AppException(VehicleErrorCodes.PlateRegisteredElsewhere, ErrorKind.Conflict, innerException: exception);
        }

        if (refusal is not null)
        {
            throw refusal;
        }

        return new AddVehicleOutDto(vehicle.Id, AddVehicleOutcome.Transferred);
    }

    /// <summary>
    /// Returns null for the right code, or the error to return: locked after 5 wrong codes in 15 minutes,
    /// or incorrect after recording the attempt. A wrong code never cancels the seller's code.
    /// </summary>
    private async Task<AppException?> CheckTransferCodeAsync(
        Guid userId,
        Vehicle vehicle,
        string transferCode,
        DateTime now,
        CancellationToken cancellationToken)
    {
        // Wrong codes in the last 15 minutes; five lock until the oldest of them leaves the window
        var latestTimes = await failedAttempts.GetLatestTimesAsync(userId, vehicle.Id, VehicleRules.MaxFailedTransferCodes, cancellationToken);
        var windowStart = now - VehicleRules.TransferCodeLockWindow;
        var recentCount = latestTimes.Count(time => time > windowStart);
        if (recentCount >= VehicleRules.MaxFailedTransferCodes)
        {
            var unlocksAt = latestTimes[^1] + VehicleRules.TransferCodeLockWindow;
            var retryAfterMinutes = Math.Max(1, (int)Math.Ceiling((unlocksAt - now).TotalMinutes));
            return new AppException(
                VehicleErrorCodes.TransferCodeLocked,
                ErrorKind.TooManyRequests,
                new Dictionary<string, object> { ["retryAfterMinutes"] = retryAfterMinutes });
        }

        // The right code passes
        if (secretHasher.Matches(vehicle.TransferCodeHash!, transferCode))
        {
            return null;
        }

        // Record the wrong code and say how many tries are left
        await failedAttempts.AddAsync(TransferCodeFailedAttempt.Record(userId, vehicle.Id), cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AppException(
            VehicleErrorCodes.TransferCodeIncorrect,
            ErrorKind.InvalidRequest,
            new Dictionary<string, object> { ["attemptsLeft"] = VehicleRules.MaxFailedTransferCodes - recentCount - 1 });
    }

    /// <summary>
    /// Moves the vehicle to the buyer: the seller's copy, the end of the seller's ownership,
    /// the vehicle Active with the buyer's nickname only (D-67), then the buyer's ownership.
    /// </summary>
    private async Task TransferAsync(
        Guid buyerUserId,
        Vehicle vehicle,
        VehicleOwnership sellerOwnership,
        string? buyerNickname,
        DateTime now,
        CancellationToken cancellationToken)
    {
        // The copy is taken before the vehicle changes
        await soldVehicleCopies.AddAsync(SoldVehicleCopy.Take(vehicle, sellerOwnership), cancellationToken);
        sellerOwnership.End(VehicleOwnershipEndReason.Sold, now);
        vehicle.CompleteTransfer(buyerNickname);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // The seller's ownership is closed first, so the one-current-owner index holds
        await ownerships.AddAsync(VehicleOwnership.Start(vehicle.Id, buyerUserId), cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
