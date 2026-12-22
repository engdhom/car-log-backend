using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Abstractions.Security;
using CarLog.Application.Common.Enums;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.Vehicles.AddVehicle;
using CarLog.Application.Features.Client.Vehicles.AddVehicle.Dto;
using CarLog.Application.Features.Client.Vehicles.Common;
using CarLog.Application.Features.Client.Vehicles.Common.VehicleFormPreparer;
using CarLog.Application.Tests.Support;
using CarLog.Domain.Entities;
using CarLog.Domain.Enums;
using CarLog.Domain.ValueObjects;
using FluentValidation;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace CarLog.Application.Tests.Features.Client.Vehicles;

/// <summary>Adding a vehicle and taking over a sold one with its code (FR-8, FR-14, D-62, D-66 to D-68, D-73, D-74).</summary>
public sealed class AddVehicleUseCaseTests
{
    private const string RightCode = "12345678";
    private const string RightCodeHash = "HASH-12345678";

    private static readonly Guid UserId = Guid.NewGuid();
    private static readonly Guid SellerId = Guid.NewGuid();

    private readonly IVehicleFormPreparer formPreparer = Substitute.For<IVehicleFormPreparer>();
    private readonly IVehicleRepository vehicles = Substitute.For<IVehicleRepository>();
    private readonly IVehicleOwnershipRepository ownerships = Substitute.For<IVehicleOwnershipRepository>();
    private readonly ISoldVehicleCopyRepository soldVehicleCopies = Substitute.For<ISoldVehicleCopyRepository>();
    private readonly ITransferCodeFailedAttemptRepository failedAttempts = Substitute.For<ITransferCodeFailedAttemptRepository>();
    private readonly IUnitOfWork unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly ISecretHasher secretHasher = Substitute.For<ISecretHasher>();
    private readonly FixedTimeProvider timeProvider = new(TestData.Now);

    private readonly List<VehicleOwnership> addedOwnerships = [];
    private readonly List<SoldVehicleCopy> addedCopies = [];
    private readonly List<TransferCodeFailedAttempt> addedAttempts = [];

    public AddVehicleUseCaseTests()
    {
        formPreparer.Normalize(Arg.Any<IVehicleInput>(), Arg.Any<string?>())
            .Returns(callInfo => Form(callInfo.ArgAt<string?>(1)));
        formPreparer.HasValidPlateAsync(Arg.Any<VehicleForm>(), Arg.Any<CancellationToken>()).Returns(true);
        formPreparer.PrepareAsync(Arg.Any<IVehicleInput>(), Arg.Any<string?>(), Arg.Any<CancellationToken>())
            .Returns(callInfo => Form(callInfo.ArgAt<string?>(1)));
        secretHasher.Matches(RightCodeHash, RightCode).Returns(true);
        failedAttempts.GetLatestTimesAsync(default, default, default).ReturnsForAnyArgs(Task.FromResult<IReadOnlyList<DateTime>>([]));
        ownerships.AddAsync(Arg.Do<VehicleOwnership>(addedOwnerships.Add), Arg.Any<CancellationToken>());
        soldVehicleCopies.AddAsync(Arg.Do<SoldVehicleCopy>(addedCopies.Add), Arg.Any<CancellationToken>());
        failedAttempts.AddAsync(Arg.Do<TransferCodeFailedAttempt>(addedAttempts.Add), Arg.Any<CancellationToken>());
        unitOfWork.ExecuteInTransactionAsync(Arg.Any<Func<CancellationToken, Task>>(), Arg.Any<CancellationToken>())
            .Returns(callInfo => callInfo.Arg<Func<CancellationToken, Task>>()(CancellationToken.None));
    }

    private static VehicleForm Form(string? transferCode = null, string? nickname = "سيارتي") => new(
        Guid.NewGuid(), null, Guid.NewGuid(), null, 2024, "ابح", "1234", VehicleColor.White, null, nickname,
        "JH4KA7561MC000000", 50_000, EngineType.Diesel, null, transferCode);

    private static AddVehicleInDto Input(string? transferCode = null, Guid? userId = null) => new(
        userId ?? UserId, null, null, null, null, 2024, new("ابح", "1234"), null, null, "سيارتي", null, null, null, null, transferCode);

    private AddVehicleUseCase UseCase() =>
        new(formPreparer, vehicles, ownerships, soldVehicleCopies, failedAttempts, unitOfWork, secretHasher, timeProvider);

    /// <summary>A vehicle already registered on the plate, owned by <paramref name="ownerId"/>.</summary>
    private (Vehicle Vehicle, VehicleOwnership Ownership) Registered(Guid ownerId, bool sold, DateTime? codeExpiresAt = null)
    {
        var vehicle = Vehicle.Create(new VehicleData(Guid.NewGuid(), null, Guid.NewGuid(), null, 2018, "ابح", "1234",
            VehicleColor.Silver, null, "سيارة البائع", "1HGCM82633A004352", 125_400, EngineType.Petrol, FuelGrade.Octane91));
        if (sold)
        {
            vehicle.MarkSold(RightCodeHash, codeExpiresAt ?? TestData.Now.AddDays(10), TestData.Now.AddDays(-20));
        }

        var ownership = VehicleOwnership.Start(vehicle.Id, ownerId);
        vehicles.GetByPlateAsync("ابح", "1234", Arg.Any<CancellationToken>()).Returns(vehicle);
        ownerships.GetCurrentAsync(vehicle.Id, Arg.Any<CancellationToken>()).Returns(ownership);
        return (vehicle, ownership);
    }

    private void RecentFailures(params int[] minutesAgo) =>
        failedAttempts.GetLatestTimesAsync(UserId, Arg.Any<Guid>(), VehicleRules.MaxFailedTransferCodes, Arg.Any<CancellationToken>())
            .Returns(minutesAgo.Select(minutes => TestData.Now.AddMinutes(-minutes)).ToList());

    // ---------- New vehicle ----------

    [Fact]
    public async Task A_free_plate_creates_a_vehicle_owned_by_the_user_in_one_save()
    {
        var result = await UseCase().ExecuteAsync(Input());

        Assert.Equal(AddVehicleOutcome.Created, result.Outcome);
        var ownership = Assert.Single(addedOwnerships);
        Assert.Equal(UserId, ownership.OwnerUserId);
        Assert.Equal(result.VehicleId, ownership.VehicleId);
        await vehicles.Received(1).AddAsync(Arg.Is<Vehicle>(vehicle => vehicle.Id == result.VehicleId && vehicle.Status == VehicleStatus.Active), Arg.Any<CancellationToken>());
        await unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task The_plate_is_looked_up_in_its_cleaned_form()
    {
        await UseCase().ExecuteAsync(Input());

        await vehicles.Received(1).GetByPlateAsync("ابح", "1234", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task An_invalid_plate_is_not_looked_up_and_every_field_is_checked()
    {
        formPreparer.HasValidPlateAsync(default!).ReturnsForAnyArgs(false);
        formPreparer.PrepareAsync(default!, default, default).ThrowsAsyncForAnyArgs(new ValidationException("invalid"));

        await Assert.ThrowsAsync<ValidationException>(() => UseCase().ExecuteAsync(Input()));

        await vehicles.DidNotReceiveWithAnyArgs().GetByPlateAsync(default!, default!);
        await formPreparer.ReceivedWithAnyArgs(1).PrepareAsync(default!, default);
        await unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync();
    }

    [Fact]
    public async Task Invalid_fields_on_a_free_plate_stop_before_any_save()
    {
        formPreparer.PrepareAsync(default!, default, default).ThrowsAsyncForAnyArgs(new ValidationException("invalid"));

        await Assert.ThrowsAsync<ValidationException>(() => UseCase().ExecuteAsync(Input()));

        await vehicles.DidNotReceiveWithAnyArgs().AddAsync(default!);
        await unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync();
    }

    // ---------- Plate first (D-78) ----------

    [Fact]
    public async Task A_plate_sold_elsewhere_without_a_code_asks_for_the_code_without_checking_other_fields()
    {
        Registered(SellerId, sold: true);

        var error = await TestData.ThrowsAppException(() => UseCase().ExecuteAsync(Input()));

        Assert.Equal(VehicleErrorCodes.TransferCodeRequired, error.Code);
        await formPreparer.DidNotReceiveWithAnyArgs().PrepareAsync(default!, default);
        await formPreparer.DidNotReceiveWithAnyArgs().ValidateTransferStepAsync(default!);
    }

    [Fact]
    public async Task The_code_step_checks_only_the_code_and_nickname_then_transfers()
    {
        Registered(SellerId, sold: true);

        var result = await UseCase().ExecuteAsync(Input(RightCode));

        Assert.Equal(AddVehicleOutcome.Transferred, result.Outcome);
        await formPreparer.Received(1).ValidateTransferStepAsync(Arg.Is<VehicleForm>(form => form.TransferCode == RightCode), Arg.Any<CancellationToken>());
        await formPreparer.DidNotReceiveWithAnyArgs().PrepareAsync(default!, default);
    }

    [Fact]
    public async Task A_code_step_that_fails_its_rules_records_no_attempt_and_moves_nothing()
    {
        var (vehicle, sellerOwnership) = Registered(SellerId, sold: true);
        formPreparer.ValidateTransferStepAsync(default!).ThrowsAsyncForAnyArgs(new ValidationException("invalid"));

        await Assert.ThrowsAsync<ValidationException>(() => UseCase().ExecuteAsync(Input("1234")));

        Assert.Empty(addedAttempts);
        Assert.Equal(VehicleStatus.Sold, vehicle.Status);
        Assert.Null(sellerOwnership.EndedAt);
        await unitOfWork.DidNotReceiveWithAnyArgs().ExecuteInTransactionAsync(default!);
    }

    [Theory]
    [InlineData("own-active")]
    [InlineData("own-sold")]
    [InlineData("elsewhere-active")]
    [InlineData("free")]
    public async Task Every_other_plate_checks_every_field(string plateCase)
    {
        switch (plateCase)
        {
            case "own-active": Registered(UserId, sold: false); break;
            case "own-sold": Registered(UserId, sold: true); break;
            case "elsewhere-active": Registered(SellerId, sold: false); break;
        }

        formPreparer.PrepareAsync(default!, default, default).ThrowsAsyncForAnyArgs(new ValidationException("invalid"));

        await Assert.ThrowsAsync<ValidationException>(() => UseCase().ExecuteAsync(Input(RightCode)));

        await formPreparer.DidNotReceiveWithAnyArgs().ValidateTransferStepAsync(default!);
        secretHasher.DidNotReceiveWithAnyArgs().Matches(default!, default!);
    }

    [Fact]
    public async Task An_expired_sale_elsewhere_counts_as_active_so_every_field_is_checked()
    {
        Registered(SellerId, sold: true, codeExpiresAt: TestData.Now);

        var error = await TestData.ThrowsAppException(() => UseCase().ExecuteAsync(Input(RightCode)));

        Assert.Equal(VehicleErrorCodes.PlateRegisteredElsewhere, error.Code);
        await formPreparer.ReceivedWithAnyArgs(1).PrepareAsync(default!, default);
        await formPreparer.DidNotReceiveWithAnyArgs().ValidateTransferStepAsync(default!);
    }

    // ---------- The user's own plate (D-66) ----------

    [Fact]
    public async Task The_user_own_active_plate_fails_with_PlateAlreadyYours()
    {
        Registered(UserId, sold: false);

        var error = await TestData.ThrowsAppException(() => UseCase().ExecuteAsync(Input()));

        Assert.Equal(VehicleErrorCodes.PlateAlreadyYours, error.Code);
        Assert.Equal(ErrorKind.Conflict, error.Kind);
    }

    [Fact]
    public async Task The_user_own_untaken_sale_is_cancelled_and_the_form_values_are_ignored()
    {
        var (vehicle, _) = Registered(UserId, sold: true);

        var result = await UseCase().ExecuteAsync(Input());

        Assert.Equal(AddVehicleOutcome.SaleCancelled, result.Outcome);
        Assert.Equal(vehicle.Id, result.VehicleId);
        Assert.Equal(VehicleStatus.Active, vehicle.Status);
        Assert.Null(vehicle.TransferCodeHash);
        Assert.Equal("سيارة البائع", vehicle.Nickname);
        Assert.Equal(125_400, vehicle.OdometerKm);
        Assert.Empty(addedOwnerships);
    }

    // ---------- Another account's plate (D-62, D-68) ----------

    [Fact]
    public async Task Another_account_active_plate_fails_with_PlateRegisteredElsewhere_even_with_a_code()
    {
        Registered(SellerId, sold: false);

        var error = await TestData.ThrowsAppException(() => UseCase().ExecuteAsync(Input(RightCode)));

        Assert.Equal(VehicleErrorCodes.PlateRegisteredElsewhere, error.Code);
        secretHasher.DidNotReceiveWithAnyArgs().Matches(default!, default!);
    }

    [Fact]
    public async Task Another_account_sold_plate_without_a_code_fails_with_TransferCodeRequired()
    {
        Registered(SellerId, sold: true);

        var error = await TestData.ThrowsAppException(() => UseCase().ExecuteAsync(Input()));

        Assert.Equal(VehicleErrorCodes.TransferCodeRequired, error.Code);
        Assert.Equal(ErrorKind.Conflict, error.Kind);
        Assert.Empty(addedAttempts);
    }

    // ---------- Wrong code and lock (D-73) ----------

    [Fact]
    public async Task A_wrong_code_is_recorded_and_answers_4_attempts_left()
    {
        var (vehicle, _) = Registered(SellerId, sold: true);

        var error = await TestData.ThrowsAppException(() => UseCase().ExecuteAsync(Input("87654321")));

        Assert.Equal(VehicleErrorCodes.TransferCodeIncorrect, error.Code);
        Assert.Equal(ErrorKind.InvalidRequest, error.Kind);
        Assert.Equal(4, error.Details["attemptsLeft"]);
        var attempt = Assert.Single(addedAttempts);
        Assert.Equal(UserId, attempt.UserId);
        Assert.Equal(vehicle.Id, attempt.VehicleId);
        await unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_wrong_code_never_cancels_the_seller_code()
    {
        var (vehicle, sellerOwnership) = Registered(SellerId, sold: true);

        await TestData.ThrowsAppException(() => UseCase().ExecuteAsync(Input("87654321")));

        Assert.Equal(VehicleStatus.Sold, vehicle.Status);
        Assert.Equal(RightCodeHash, vehicle.TransferCodeHash);
        Assert.Null(sellerOwnership.EndedAt);
    }

    [Fact]
    public async Task The_fifth_wrong_code_answers_0_attempts_left()
    {
        Registered(SellerId, sold: true);
        RecentFailures(1, 2, 3, 4);

        var error = await TestData.ThrowsAppException(() => UseCase().ExecuteAsync(Input("87654321")));

        Assert.Equal(0, error.Details["attemptsLeft"]);
    }

    [Fact]
    public async Task Five_wrong_codes_in_15_minutes_lock_even_the_right_code()
    {
        Registered(SellerId, sold: true);
        RecentFailures(1, 2, 3, 4, 10);

        var error = await TestData.ThrowsAppException(() => UseCase().ExecuteAsync(Input(RightCode)));

        Assert.Equal(VehicleErrorCodes.TransferCodeLocked, error.Code);
        Assert.Equal(ErrorKind.TooManyRequests, error.Kind);
        Assert.Equal(5, error.Details["retryAfterMinutes"]);
        Assert.Empty(addedOwnerships);
        Assert.Empty(addedAttempts);
    }

    [Fact]
    public async Task The_lock_runs_15_minutes_from_the_oldest_of_the_five()
    {
        Registered(SellerId, sold: true);
        RecentFailures(0, 0, 0, 0, 0);

        var error = await TestData.ThrowsAppException(() => UseCase().ExecuteAsync(Input(RightCode)));

        Assert.Equal(15, error.Details["retryAfterMinutes"]);
    }

    [Fact]
    public async Task A_lock_about_to_end_still_answers_at_least_one_minute()
    {
        Registered(SellerId, sold: true);
        failedAttempts.GetLatestTimesAsync(UserId, Arg.Any<Guid>(), VehicleRules.MaxFailedTransferCodes, Arg.Any<CancellationToken>())
            .Returns(Enumerable.Repeat(TestData.Now.AddMinutes(-15).AddSeconds(1), 5).ToList());

        var error = await TestData.ThrowsAppException(() => UseCase().ExecuteAsync(Input(RightCode)));

        Assert.Equal(1, error.Details["retryAfterMinutes"]);
    }

    [Fact]
    public async Task Wrong_codes_older_than_15_minutes_do_not_count()
    {
        Registered(SellerId, sold: true);
        RecentFailures(1, 2, 3, 4, 15);

        var result = await UseCase().ExecuteAsync(Input(RightCode));

        Assert.Equal(AddVehicleOutcome.Transferred, result.Outcome);
    }

    [Fact]
    public async Task The_lock_is_per_user_another_buyer_is_not_locked()
    {
        Registered(SellerId, sold: true);
        RecentFailures(1, 2, 3, 4, 5);

        var result = await UseCase().ExecuteAsync(Input(RightCode, userId: Guid.NewGuid()));

        Assert.Equal(AddVehicleOutcome.Transferred, result.Outcome);
    }

    // ---------- Hand-over (D-65, D-67) ----------

    [Fact]
    public async Task The_right_code_moves_the_vehicle_with_its_details_and_only_the_buyer_nickname()
    {
        var (vehicle, sellerOwnership) = Registered(SellerId, sold: true);
        formPreparer.Normalize(Arg.Any<IVehicleInput>(), Arg.Any<string?>())
            .Returns(Form(RightCode, nickname: "سيارة المشتري") with { OdometerKm = 1, Vin = null, ModelYear = 2026 });

        var result = await UseCase().ExecuteAsync(Input(RightCode));

        Assert.Equal(AddVehicleOutcome.Transferred, result.Outcome);
        Assert.Equal(vehicle.Id, result.VehicleId);
        Assert.Equal(VehicleStatus.Active, vehicle.Status);
        Assert.Equal("سيارة المشتري", vehicle.Nickname);
        Assert.Equal(125_400, vehicle.OdometerKm);
        Assert.Equal("1HGCM82633A004352", vehicle.Vin);
        Assert.Equal(2018, vehicle.ModelYear);
        Assert.Null(vehicle.TransferCodeHash);
        Assert.Equal(VehicleOwnershipEndReason.Sold, sellerOwnership.EndReason);
        Assert.Equal(TestData.Now, sellerOwnership.EndedAt);
        var buyerOwnership = Assert.Single(addedOwnerships);
        Assert.Equal(UserId, buyerOwnership.OwnerUserId);
        Assert.Equal(vehicle.Id, buyerOwnership.VehicleId);
    }

    [Fact]
    public async Task The_seller_copy_keeps_the_seller_nickname_and_the_sale_day()
    {
        var (_, sellerOwnership) = Registered(SellerId, sold: true);

        await UseCase().ExecuteAsync(Input(RightCode));

        var copy = Assert.Single(addedCopies);
        Assert.Equal(SellerId, copy.OwnerUserId);
        Assert.Equal(sellerOwnership.Id, copy.VehicleOwnershipId);
        Assert.Equal("سيارة البائع", copy.Nickname);
        Assert.Equal(TestData.Now.AddDays(-20), copy.MarkedSoldAt);
        Assert.Equal(125_400, copy.OdometerKm);
    }

    [Fact]
    public async Task The_hand_over_runs_in_one_transaction_and_closes_the_seller_before_opening_the_buyer()
    {
        Registered(SellerId, sold: true);
        var order = new List<string>();
        unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>()).Returns(1).AndDoes(_ => order.Add($"save:{addedOwnerships.Count}"));

        await UseCase().ExecuteAsync(Input(RightCode));

        await unitOfWork.Received(1).ExecuteInTransactionAsync(Arg.Any<Func<CancellationToken, Task>>(), Arg.Any<CancellationToken>());
        Assert.Equal(["save:0", "save:1"], order);
    }

    // ---------- One code check at a time per user and vehicle (D-73, 5428153) ----------

    /// <summary>Runs the transaction body for real and notes the order of the calls inside and outside it.</summary>
    private List<string> TrackTransaction()
    {
        var calls = new List<string>();
        var insideTransaction = false;
        unitOfWork.ExecuteInTransactionAsync(Arg.Any<Func<CancellationToken, Task>>(), Arg.Any<CancellationToken>())
            .Returns(async callInfo =>
            {
                insideTransaction = true;
                calls.Add("begin");
                await callInfo.Arg<Func<CancellationToken, Task>>()(CancellationToken.None);
                calls.Add("commit");
                insideTransaction = false;
            });
        unitOfWork.AcquireExclusiveLockAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask)
            .AndDoes(callInfo => calls.Add($"lock:{callInfo.Arg<string>()}:{insideTransaction}"));
        failedAttempts.GetLatestTimesAsync(default, default, default)
            .ReturnsForAnyArgs(Task.FromResult<IReadOnlyList<DateTime>>([]))
            .AndDoes(_ => calls.Add($"count:{insideTransaction}"));
        unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>()).Returns(1).AndDoes(_ => calls.Add($"save:{insideTransaction}"));
        return calls;
    }

    [Fact]
    public async Task The_lock_named_for_the_user_and_vehicle_is_taken_inside_the_transaction_before_the_count()
    {
        var (vehicle, _) = Registered(SellerId, sold: true);
        var calls = TrackTransaction();

        await TestData.ThrowsAppException(() => UseCase().ExecuteAsync(Input("87654321")));

        Assert.Equal(["begin", $"lock:TransferCode:{UserId}:{vehicle.Id}:True", "count:True", "save:True", "commit"], calls);
    }

    [Fact]
    public async Task A_wrong_code_is_thrown_after_the_commit_so_its_attempt_is_kept()
    {
        Registered(SellerId, sold: true);
        var calls = TrackTransaction();

        var error = await TestData.ThrowsAppException(() => UseCase().ExecuteAsync(Input("87654321")));

        Assert.Equal(VehicleErrorCodes.TransferCodeIncorrect, error.Code);
        Assert.Equal("commit", calls[^1]);
        Assert.Single(addedAttempts);
    }

    [Fact]
    public async Task A_lock_refusal_is_also_thrown_after_the_commit_and_records_nothing()
    {
        Registered(SellerId, sold: true);
        var calls = TrackTransaction();
        failedAttempts.GetLatestTimesAsync(default, default, default)
            .ReturnsForAnyArgs(Enumerable.Repeat(TestData.Now.AddMinutes(-1), 5).ToList());

        var error = await TestData.ThrowsAppException(() => UseCase().ExecuteAsync(Input(RightCode)));

        Assert.Equal(VehicleErrorCodes.TransferCodeLocked, error.Code);
        Assert.Equal("commit", calls[^1]);
        Assert.Empty(addedAttempts);
    }

    [Fact]
    public async Task The_right_code_transfers_inside_the_same_locked_transaction()
    {
        Registered(SellerId, sold: true);
        var calls = TrackTransaction();

        await UseCase().ExecuteAsync(Input(RightCode));

        await unitOfWork.Received(1).ExecuteInTransactionAsync(Arg.Any<Func<CancellationToken, Task>>(), Arg.Any<CancellationToken>());
        Assert.Equal("begin", calls[0]);
        Assert.StartsWith("lock:", calls[1]);
        Assert.Equal(["save:True", "save:True"], calls.Where(call => call.StartsWith("save:")));
        Assert.Equal("commit", calls[^1]);
    }

    [Fact]
    public async Task Paths_without_a_code_check_take_no_lock()
    {
        await UseCase().ExecuteAsync(Input());
        Registered(SellerId, sold: true);
        await TestData.ThrowsAppException(() => UseCase().ExecuteAsync(Input()));

        await unitOfWork.DidNotReceiveWithAnyArgs().AcquireExclusiveLockAsync(default!);
    }

    [Fact]
    public async Task A_second_buyer_who_loses_the_race_gets_PlateRegisteredElsewhere()
    {
        Registered(SellerId, sold: true);
        unitOfWork.ExecuteInTransactionAsync(Arg.Any<Func<CancellationToken, Task>>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new AppException(CommonErrorCodes.ConcurrencyConflict, ErrorKind.Conflict));

        var error = await TestData.ThrowsAppException(() => UseCase().ExecuteAsync(Input(RightCode)));

        Assert.Equal(VehicleErrorCodes.PlateRegisteredElsewhere, error.Code);
    }

    // ---------- Expired sale (D-74) ----------

    [Fact]
    public async Task An_expired_sale_returns_to_the_seller_so_the_plate_is_simply_taken()
    {
        var (vehicle, _) = Registered(SellerId, sold: true, codeExpiresAt: TestData.Now.AddMinutes(-1));

        var error = await TestData.ThrowsAppException(() => UseCase().ExecuteAsync(Input(RightCode)));

        Assert.Equal(VehicleErrorCodes.PlateRegisteredElsewhere, error.Code);
        Assert.Equal(VehicleStatus.Active, vehicle.Status);
        Assert.NotNull(vehicle.SaleExpiredNoticeAt);
        await unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        Assert.Empty(addedAttempts);
    }

    [Fact]
    public async Task The_seller_typing_their_own_expired_plate_gets_PlateAlreadyYours()
    {
        Registered(UserId, sold: true, codeExpiresAt: TestData.Now);

        var error = await TestData.ThrowsAppException(() => UseCase().ExecuteAsync(Input()));

        Assert.Equal(VehicleErrorCodes.PlateAlreadyYours, error.Code);
    }

    [Fact]
    public async Task A_plate_without_a_current_owner_is_a_data_error_not_a_free_plate()
    {
        var (vehicle, _) = Registered(SellerId, sold: false);
        ownerships.GetCurrentAsync(vehicle.Id, Arg.Any<CancellationToken>()).Returns((VehicleOwnership?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() => UseCase().ExecuteAsync(Input()));

        Assert.Empty(addedOwnerships);
    }
}
