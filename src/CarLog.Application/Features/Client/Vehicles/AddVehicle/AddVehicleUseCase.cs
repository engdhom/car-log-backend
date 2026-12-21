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
        var form = await formPreparer.PrepareAsync(input, input.TransferCode, cancellationToken);
        var now = timeProvider.GetUtcNow().UtcDateTime;

        // A free plate is a new vehicle
        var vehicle = await vehicles.GetByPlateAsync(form.PlateLetters, form.PlateDigits, cancellationToken);
        if (vehicle is null)
        {
            return await CreateAsync(input.UserId, form, cancellationToken);
        }

        // An expired sale returns to the seller first, so its plate is simply taken (D-74)
        if (vehicle.ExpireSaleIfDue(now))
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        var currentOwnership = await ownerships.GetCurrentAsync(vehicle.Id, cancellationToken)
            ?? throw new InvalidOperationException($"Vehicle {vehicle.Id} has no current owner.");

        // The user's own plate: refused while active, an untaken sale is cancelled (D-66)
        if (currentOwnership.OwnerUserId == input.UserId)
        {
            return await ReclaimOwnSaleAsync(vehicle, cancellationToken);
        }

        // Another account: only a sold vehicle with the right code moves (D-62, D-68)
        if (vehicle.Status == VehicleStatus.Active)
        {
            throw new AppException(VehicleErrorCodes.PlateRegisteredElsewhere, ErrorKind.Conflict);
        }

        if (form.TransferCode is null)
        {
            throw new AppException(VehicleErrorCodes.TransferCodeRequired, ErrorKind.Conflict);
        }

        await EnsureTransferCodeMatchesAsync(input.UserId, vehicle, form.TransferCode, now, cancellationToken);

        return await TakeOverAsync(input.UserId, vehicle, currentOwnership, form.Nickname, now, cancellationToken);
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
    /// Checks the code with the per user and vehicle lock (D-73). A wrong code is recorded
    /// and never cancels the seller's code.
    /// </summary>
    private async Task EnsureTransferCodeMatchesAsync(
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
            throw new AppException(
                VehicleErrorCodes.TransferCodeLocked,
                ErrorKind.TooManyRequests,
                new Dictionary<string, object> { ["retryAfterMinutes"] = retryAfterMinutes });
        }

        // The right code passes
        if (secretHasher.Matches(vehicle.TransferCodeHash!, transferCode))
        {
            return;
        }

        // Record the wrong code and say how many tries are left
        await failedAttempts.AddAsync(TransferCodeFailedAttempt.Record(userId, vehicle.Id), cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        throw new AppException(
            VehicleErrorCodes.TransferCodeIncorrect,
            ErrorKind.InvalidRequest,
            new Dictionary<string, object> { ["attemptsLeft"] = VehicleRules.MaxFailedTransferCodes - recentCount - 1 });
    }

    /// <summary>
    /// Moves the vehicle to the buyer in one transaction: the seller's copy, the end of the seller's ownership,
    /// the vehicle Active with the buyer's nickname only (D-67), then the buyer's ownership.
    /// </summary>
    private async Task<AddVehicleOutDto> TakeOverAsync(
        Guid buyerUserId,
        Vehicle vehicle,
        VehicleOwnership sellerOwnership,
        string? buyerNickname,
        DateTime now,
        CancellationToken cancellationToken)
    {
        try
        {
            await unitOfWork.ExecuteInTransactionAsync(async transactionToken =>
            {
                // The copy is taken before the vehicle changes
                await soldVehicleCopies.AddAsync(SoldVehicleCopy.Take(vehicle, sellerOwnership), transactionToken);
                sellerOwnership.End(VehicleOwnershipEndReason.Sold, now);
                vehicle.CompleteTransfer(buyerNickname);
                await unitOfWork.SaveChangesAsync(transactionToken);

                // The seller's ownership is closed first, so the one-current-owner index holds
                await ownerships.AddAsync(VehicleOwnership.Start(vehicle.Id, buyerUserId), transactionToken);
                await unitOfWork.SaveChangesAsync(transactionToken);
            }, cancellationToken);
        }
        catch (AppException exception) when (exception.Code == CommonErrorCodes.ConcurrencyConflict)
        {
            // Another buyer with the right code was first (FR-14)
            throw new AppException(VehicleErrorCodes.PlateRegisteredElsewhere, ErrorKind.Conflict, innerException: exception);
        }

        return new AddVehicleOutDto(vehicle.Id, AddVehicleOutcome.Transferred);
    }
}
