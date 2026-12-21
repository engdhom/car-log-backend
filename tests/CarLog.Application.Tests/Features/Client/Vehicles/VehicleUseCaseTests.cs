using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Abstractions.Security;
using CarLog.Application.Common.Enums;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.Vehicles.CancelVehicleSale;
using CarLog.Application.Features.Client.Vehicles.CancelVehicleSale.Dto;
using CarLog.Application.Features.Client.Vehicles.Common;
using CarLog.Application.Features.Client.Vehicles.Common.OwnedVehicleFinder;
using CarLog.Application.Features.Client.Vehicles.Common.TransferCodeIssuer;
using CarLog.Application.Features.Client.Vehicles.Common.VehicleFormPreparer;
using CarLog.Application.Features.Client.Vehicles.Common.VehicleReader;
using CarLog.Application.Features.Client.Vehicles.DeleteSoldVehicleCopy;
using CarLog.Application.Features.Client.Vehicles.DeleteSoldVehicleCopy.Dto;
using CarLog.Application.Features.Client.Vehicles.DeleteVehicle;
using CarLog.Application.Features.Client.Vehicles.DeleteVehicle.Dto;
using CarLog.Application.Features.Client.Vehicles.GetSoldVehicleCopy;
using CarLog.Application.Features.Client.Vehicles.GetSoldVehicleCopy.Dto;
using CarLog.Application.Features.Client.Vehicles.GetVehicle;
using CarLog.Application.Features.Client.Vehicles.GetVehicle.Dto;
using CarLog.Application.Features.Client.Vehicles.GetVehicles;
using CarLog.Application.Features.Client.Vehicles.GetVehicles.Dto;
using CarLog.Application.Features.Client.Vehicles.MarkVehicleSold;
using CarLog.Application.Features.Client.Vehicles.MarkVehicleSold.Dto;
using CarLog.Application.Features.Client.Vehicles.RenewTransferCode;
using CarLog.Application.Features.Client.Vehicles.RenewTransferCode.Dto;
using CarLog.Application.Features.Client.Vehicles.UpdateVehicle;
using CarLog.Application.Features.Client.Vehicles.UpdateVehicle.Dto;
using CarLog.Application.Tests.Support;
using CarLog.Domain.Entities;
using CarLog.Domain.Enums;
using CarLog.Domain.ValueObjects;
using NSubstitute;

namespace CarLog.Application.Tests.Features.Client.Vehicles;

/// <summary>Shared set-up: one vehicle owned by the user, found through the real <see cref="OwnedVehicleFinder"/>.</summary>
public abstract class OwnedVehicleTestBase
{
    protected static readonly Guid UserId = Guid.NewGuid();

    protected readonly IVehicleOwnershipRepository Ownerships = Substitute.For<IVehicleOwnershipRepository>();
    protected readonly IVehicleRepository Vehicles = Substitute.For<IVehicleRepository>();
    protected readonly IUnitOfWork UnitOfWork = Substitute.For<IUnitOfWork>();
    private protected readonly FixedTimeProvider TimeProvider = new(TestData.Now);
    protected readonly Vehicle Vehicle;
    protected readonly VehicleOwnership Ownership;

    protected OwnedVehicleTestBase()
    {
        Vehicle = Vehicle.Create(Data("ابح", "1234"));
        Ownership = VehicleOwnership.Start(Vehicle.Id, UserId);
        Ownerships.GetOwnedAsync(Vehicle.Id, UserId, Arg.Any<CancellationToken>()).Returns(new OwnedVehicle(Vehicle, Ownership));
    }

    protected static VehicleData Data(string letters, string digits, string? nickname = "سيارتي") => new(
        Guid.NewGuid(), null, Guid.NewGuid(), null, 2020, letters, digits, VehicleColor.Blue, null, nickname, null, 90_000, EngineType.Petrol, null);

    internal OwnedVehicleFinder Finder() => new(Ownerships, UnitOfWork, TimeProvider);

    protected void MarkSold(DateTime? expiresAt = null) =>
        Vehicle.MarkSold("HASH-OLD", expiresAt ?? TestData.Now.AddDays(30), TestData.Now.AddDays(-1));
}

/// <summary>Finding the user's own vehicle (FR-10 rule 7, D-74).</summary>
public sealed class OwnedVehicleFinderTests : OwnedVehicleTestBase
{
    [Fact]
    public async Task Another_user_vehicle_looks_exactly_like_an_unknown_one()
    {
        var error = await TestData.ThrowsAppException(() => Finder().GetAsync(Vehicle.Id, Guid.NewGuid()));

        Assert.Equal(VehicleErrorCodes.VehicleNotFound, error.Code);
        Assert.Equal(ErrorKind.NotFound, error.Kind);
    }

    [Fact]
    public async Task An_expired_sale_is_returned_to_active_and_saved_before_use()
    {
        MarkSold(expiresAt: TestData.Now);

        var owned = await Finder().GetAsync(Vehicle.Id, UserId);

        Assert.Equal(VehicleStatus.Active, owned.Vehicle.Status);
        await UnitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_valid_sale_is_left_alone_and_nothing_is_saved()
    {
        MarkSold();

        await Finder().GetAsync(Vehicle.Id, UserId);

        Assert.Equal(VehicleStatus.Sold, Vehicle.Status);
        await UnitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync();
    }
}

/// <summary>Editing (FR-11, D-59, D-62).</summary>
public sealed class UpdateVehicleUseCaseTests : OwnedVehicleTestBase
{
    private readonly IVehicleFormPreparer formPreparer = Substitute.For<IVehicleFormPreparer>();
    private readonly IVehicleReader vehicleReader = Substitute.For<IVehicleReader>();
    private VehicleForm form = new(null, "شيري", null, "تيجو", 2021, "طسع", "77", null, null, null, null, 95_000, null, null, null);

    public UpdateVehicleUseCaseTests()
    {
        formPreparer.PrepareAsync(Arg.Any<IVehicleInput>(), Arg.Any<string?>(), Arg.Any<CancellationToken>()).Returns(_ => form);
    }

    private UpdateVehicleUseCase UseCase() => new(Finder(), formPreparer, Vehicles, Ownerships, vehicleReader, UnitOfWork);

    private static UpdateVehicleInDto Input(Guid vehicleId, Guid? userId = null) => new(
        userId ?? UserId, vehicleId, null, null, null, null, 2021, new("طسع", "77"), null, null, null, null, null, null, null);

    [Fact]
    public async Task Every_field_is_replaced_and_saved()
    {
        await UseCase().ExecuteAsync(Input(Vehicle.Id));

        Assert.Equal("شيري", Vehicle.MakeOtherName);
        Assert.Null(Vehicle.MakeId);
        Assert.Equal("طسع", Vehicle.PlateLetters);
        Assert.Null(Vehicle.Nickname);
        Assert.Equal(95_000, Vehicle.OdometerKm);
        await UnitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await vehicleReader.Received(1).ReadDetailsAsync(Arg.Is<OwnedVehicle>(owned => owned.Vehicle == Vehicle), false, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_lower_odometer_is_allowed()
    {
        form = form with { OdometerKm = 10 };

        await UseCase().ExecuteAsync(Input(Vehicle.Id));

        Assert.Equal(10, Vehicle.OdometerKm);
    }

    [Fact]
    public async Task Another_user_vehicle_fails_with_VehicleNotFound_before_the_form_is_checked()
    {
        var error = await TestData.ThrowsAppException(() => UseCase().ExecuteAsync(Input(Vehicle.Id, Guid.NewGuid())));

        Assert.Equal(VehicleErrorCodes.VehicleNotFound, error.Code);
        await formPreparer.DidNotReceiveWithAnyArgs().PrepareAsync(default!, default);
    }

    [Fact]
    public async Task A_vehicle_marked_sold_cannot_be_edited_and_the_form_is_not_checked()
    {
        MarkSold();

        var error = await TestData.ThrowsAppException(() => UseCase().ExecuteAsync(Input(Vehicle.Id)));

        Assert.Equal(VehicleErrorCodes.VehicleSold, error.Code);
        Assert.Equal(ErrorKind.Conflict, error.Kind);
        await formPreparer.DidNotReceiveWithAnyArgs().PrepareAsync(default!, default);
        Assert.Equal("ابح", Vehicle.PlateLetters);
    }

    [Fact]
    public async Task An_expired_sale_can_be_edited_again()
    {
        MarkSold(expiresAt: TestData.Now.AddSeconds(-1));

        await UseCase().ExecuteAsync(Input(Vehicle.Id));

        Assert.Equal("طسع", Vehicle.PlateLetters);
    }

    [Fact]
    public async Task Keeping_the_same_plate_does_not_look_it_up()
    {
        form = form with { PlateLetters = "ابح", PlateDigits = "1234" };

        await UseCase().ExecuteAsync(Input(Vehicle.Id));

        await Vehicles.DidNotReceiveWithAnyArgs().GetByPlateAsync(default!, default!);
    }

    [Fact]
    public async Task A_new_plate_of_another_own_vehicle_fails_with_PlateAlreadyYours()
    {
        var other = Vehicle.Create(Data("طسع", "77"));
        Vehicles.GetByPlateAsync("طسع", "77", Arg.Any<CancellationToken>()).Returns(other);
        Ownerships.GetCurrentAsync(other.Id, Arg.Any<CancellationToken>()).Returns(VehicleOwnership.Start(other.Id, UserId));

        var error = await TestData.ThrowsAppException(() => UseCase().ExecuteAsync(Input(Vehicle.Id)));

        Assert.Equal(VehicleErrorCodes.PlateAlreadyYours, error.Code);
        Assert.Equal("ابح", Vehicle.PlateLetters);
        await UnitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_new_plate_of_another_account_active_or_sold_fails_with_PlateRegisteredElsewhere(bool sold)
    {
        var other = Vehicle.Create(Data("طسع", "77"));
        if (sold)
        {
            other.MarkSold("HASH", TestData.Now.AddDays(5), TestData.Now);
        }

        Vehicles.GetByPlateAsync("طسع", "77", Arg.Any<CancellationToken>()).Returns(other);
        Ownerships.GetCurrentAsync(other.Id, Arg.Any<CancellationToken>()).Returns(VehicleOwnership.Start(other.Id, Guid.NewGuid()));

        var error = await TestData.ThrowsAppException(() => UseCase().ExecuteAsync(Input(Vehicle.Id)));

        Assert.Equal(VehicleErrorCodes.PlateRegisteredElsewhere, error.Code);
    }
}

/// <summary>Deleting (FR-12).</summary>
public sealed class DeleteVehicleUseCaseTests : OwnedVehicleTestBase
{
    private DeleteVehicleUseCase UseCase() => new(Ownerships, Vehicles, UnitOfWork, TimeProvider);

    [Fact]
    public async Task The_ownership_ends_as_deleted_and_the_vehicle_is_removed_in_one_save()
    {
        await UseCase().ExecuteAsync(new DeleteVehicleInDto(UserId, Vehicle.Id));

        Assert.Equal(VehicleOwnershipEndReason.Deleted, Ownership.EndReason);
        Assert.Equal(TestData.Now, Ownership.EndedAt);
        Vehicles.Received(1).Remove(Vehicle);
        await UnitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Deleting_an_untaken_sale_cancels_it_so_the_code_stops_working()
    {
        MarkSold();

        await UseCase().ExecuteAsync(new DeleteVehicleInDto(UserId, Vehicle.Id));

        Assert.Equal(VehicleStatus.Active, Vehicle.Status);
        Assert.Null(Vehicle.TransferCodeHash);
        Vehicles.Received(1).Remove(Vehicle);
    }

    [Fact]
    public async Task Another_user_vehicle_is_silently_left_alone()
    {
        await UseCase().ExecuteAsync(new DeleteVehicleInDto(Guid.NewGuid(), Vehicle.Id));

        Assert.Null(Ownership.EndedAt);
        Vehicles.DidNotReceiveWithAnyArgs().Remove(default!);
        await UnitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync();
    }
}

/// <summary>Marking sold, a new code and cancelling the sale (FR-14, D-66, D-76).</summary>
public sealed class SaleUseCaseTests : OwnedVehicleTestBase
{
    private readonly ITransferCodeIssuer issuer = Substitute.For<ITransferCodeIssuer>();
    private int issued;

    public SaleUseCaseTests()
    {
        issuer.IssueAsync(Arg.Any<DateTime>(), Arg.Any<CancellationToken>())
            .Returns(callInfo =>
            {
                issued++;
                return new IssuedTransferCode($"0000000{issued}", $"HASH-{issued}", callInfo.Arg<DateTime>().AddDays(30));
            });
    }

    [Fact]
    public async Task Marking_sold_returns_the_code_once_and_stores_only_its_hash()
    {
        var result = await new MarkVehicleSoldUseCase(Finder(), issuer, UnitOfWork, TimeProvider)
            .ExecuteAsync(new MarkVehicleSoldInDto(UserId, Vehicle.Id));

        Assert.Equal("00000001", result.TransferCode);
        Assert.Equal(TestData.Now, result.MarkedSoldAt);
        Assert.Equal(TestData.Now.AddDays(30), result.TransferCodeExpiresAt);
        Assert.Equal(VehicleStatus.Sold, Vehicle.Status);
        Assert.Equal("HASH-1", Vehicle.TransferCodeHash);
        Assert.Null(Ownership.EndedAt);
        await UnitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_vehicle_already_marked_sold_fails_with_VehicleSold_and_keeps_its_code()
    {
        MarkSold();

        var error = await TestData.ThrowsAppException(() => new MarkVehicleSoldUseCase(Finder(), issuer, UnitOfWork, TimeProvider)
            .ExecuteAsync(new MarkVehicleSoldInDto(UserId, Vehicle.Id)));

        Assert.Equal(VehicleErrorCodes.VehicleSold, error.Code);
        Assert.Equal("HASH-OLD", Vehicle.TransferCodeHash);
        Assert.Equal(0, issued);
    }

    [Fact]
    public async Task Another_user_cannot_mark_it_sold()
    {
        var error = await TestData.ThrowsAppException(() => new MarkVehicleSoldUseCase(Finder(), issuer, UnitOfWork, TimeProvider)
            .ExecuteAsync(new MarkVehicleSoldInDto(Guid.NewGuid(), Vehicle.Id)));

        Assert.Equal(VehicleErrorCodes.VehicleNotFound, error.Code);
        Assert.Equal(VehicleStatus.Active, Vehicle.Status);
    }

    [Fact]
    public async Task A_new_code_replaces_the_old_one_and_runs_30_days_from_now()
    {
        MarkSold(expiresAt: TestData.Now.AddDays(3));

        var result = await new RenewTransferCodeUseCase(Finder(), issuer, UnitOfWork, TimeProvider)
            .ExecuteAsync(new RenewTransferCodeInDto(UserId, Vehicle.Id));

        Assert.Equal("00000001", result.TransferCode);
        Assert.Equal("HASH-1", Vehicle.TransferCodeHash);
        Assert.Equal(TestData.Now.AddDays(30), Vehicle.TransferCodeExpiresAt);
        Assert.Equal(TestData.Now.AddDays(-1), Vehicle.MarkedSoldAt);
    }

    [Fact]
    public async Task A_new_code_needs_a_vehicle_marked_sold()
    {
        var error = await TestData.ThrowsAppException(() => new RenewTransferCodeUseCase(Finder(), issuer, UnitOfWork, TimeProvider)
            .ExecuteAsync(new RenewTransferCodeInDto(UserId, Vehicle.Id)));

        Assert.Equal(VehicleErrorCodes.VehicleNotSold, error.Code);
        Assert.Equal(0, issued);
    }

    [Fact]
    public async Task An_expired_sale_cannot_get_a_new_code_it_is_active_again()
    {
        MarkSold(expiresAt: TestData.Now);

        var error = await TestData.ThrowsAppException(() => new RenewTransferCodeUseCase(Finder(), issuer, UnitOfWork, TimeProvider)
            .ExecuteAsync(new RenewTransferCodeInDto(UserId, Vehicle.Id)));

        Assert.Equal(VehicleErrorCodes.VehicleNotSold, error.Code);
    }

    [Fact]
    public async Task Cancelling_returns_it_to_active_and_the_code_stops()
    {
        MarkSold();

        await new CancelVehicleSaleUseCase(Finder(), UnitOfWork).ExecuteAsync(new CancelVehicleSaleInDto(UserId, Vehicle.Id));

        Assert.Equal(VehicleStatus.Active, Vehicle.Status);
        Assert.Null(Vehicle.TransferCodeHash);
        await UnitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Cancelling_an_active_vehicle_fails_with_VehicleNotSold()
    {
        var error = await TestData.ThrowsAppException(() =>
            new CancelVehicleSaleUseCase(Finder(), UnitOfWork).ExecuteAsync(new CancelVehicleSaleInDto(UserId, Vehicle.Id)));

        Assert.Equal(VehicleErrorCodes.VehicleNotSold, error.Code);
    }
}

/// <summary>Details with the one-time expiry notice (FR-10, D-74).</summary>
public sealed class GetVehicleUseCaseTests : OwnedVehicleTestBase
{
    private readonly IVehicleReader vehicleReader = Substitute.For<IVehicleReader>();

    private GetVehicleUseCase UseCase() => new(Finder(), vehicleReader, UnitOfWork);

    [Fact]
    public async Task The_expiry_notice_shows_on_the_first_read_only()
    {
        MarkSold(expiresAt: TestData.Now.AddMinutes(-5));

        await UseCase().ExecuteAsync(new GetVehicleInDto(UserId, Vehicle.Id));
        await UseCase().ExecuteAsync(new GetVehicleInDto(UserId, Vehicle.Id));

        Received.InOrder(() =>
        {
            vehicleReader.ReadDetailsAsync(Arg.Any<OwnedVehicle>(), true, Arg.Any<CancellationToken>());
            vehicleReader.ReadDetailsAsync(Arg.Any<OwnedVehicle>(), false, Arg.Any<CancellationToken>());
        });
        Assert.Null(Vehicle.SaleExpiredNoticeAt);
    }

    [Fact]
    public async Task A_normal_read_shows_no_notice_and_saves_nothing()
    {
        await UseCase().ExecuteAsync(new GetVehicleInDto(UserId, Vehicle.Id));

        await vehicleReader.Received(1).ReadDetailsAsync(Arg.Any<OwnedVehicle>(), false, Arg.Any<CancellationToken>());
        await UnitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync();
    }

    [Fact]
    public async Task Another_user_gets_VehicleNotFound()
    {
        var error = await TestData.ThrowsAppException(() => UseCase().ExecuteAsync(new GetVehicleInDto(Guid.NewGuid(), Vehicle.Id)));

        Assert.Equal(VehicleErrorCodes.VehicleNotFound, error.Code);
    }
}

/// <summary>The list order (FR-9) and the seller's copies (FR-14, D-65).</summary>
public sealed class VehicleListAndCopyTests
{
    private static readonly Guid UserId = Guid.NewGuid();

    private readonly IVehicleOwnershipRepository ownerships = Substitute.For<IVehicleOwnershipRepository>();
    private readonly ISoldVehicleCopyRepository copies = Substitute.For<ISoldVehicleCopyRepository>();
    private readonly IVehicleReferenceRepository references = Substitute.For<IVehicleReferenceRepository>();
    private readonly IUnitOfWork unitOfWork = Substitute.For<IUnitOfWork>();

    public VehicleListAndCopyTests()
    {
        references.GetMakesByIdsAsync(default!).ReturnsForAnyArgs(Task.FromResult<IReadOnlyList<VehicleMake>>([]));
        references.GetModelsByIdsAsync(default!).ReturnsForAnyArgs(Task.FromResult<IReadOnlyList<VehicleModel>>([]));
        copies.GetAllOwnedAsync(default).ReturnsForAnyArgs(Task.FromResult<IReadOnlyList<SoldVehicleCopy>>([]));
    }

    private VehicleReader Reader() => new(references);

    private static OwnedVehicle Owned(string nickname, DateTime ownedSince, DateTime? soldAt = null, DateTime? expiresAt = null)
    {
        var vehicle = Vehicle.Create(new VehicleData(null, "شيري", null, "تيجو", 2020, "ابح", "1", null, null, nickname, null, null, null, null));
        if (soldAt is { } markedSoldAt)
        {
            vehicle.MarkSold("HASH", expiresAt ?? TestData.Now.AddDays(10), markedSoldAt);
        }

        return new OwnedVehicle(vehicle, VehicleOwnership.Start(vehicle.Id, UserId).CreatedAt(ownedSince));
    }

    private static SoldVehicleCopy Copy(string nickname, DateTime soldAt)
    {
        var vehicle = Vehicle.Create(new VehicleData(null, "شيري", null, "تيجو", 2020, "ابح", "2", null, null, nickname, null, null, null, null));
        vehicle.MarkSold("HASH", soldAt.AddDays(30), soldAt);
        return SoldVehicleCopy.Take(vehicle, VehicleOwnership.Start(vehicle.Id, UserId));
    }

    [Fact]
    public async Task Active_first_by_newest_ownership_then_untaken_sales_by_newest_sale_then_copies()
    {
        ownerships.GetAllOwnedAsync(UserId, Arg.Any<CancellationToken>()).Returns([
            Owned("sold-old", TestData.Now.AddDays(-50), soldAt: TestData.Now.AddDays(-9)),
            Owned("active-old", TestData.Now.AddDays(-40)),
            Owned("sold-new", TestData.Now.AddDays(-60), soldAt: TestData.Now.AddDays(-1)),
            Owned("active-new", TestData.Now.AddDays(-2)),
        ]);
        copies.GetAllOwnedAsync(UserId, Arg.Any<CancellationToken>()).Returns([Copy("copy-new", TestData.Now.AddDays(-3)), Copy("copy-old", TestData.Now.AddDays(-30))]);

        var cards = await new GetVehiclesUseCase(ownerships, copies, Reader(), unitOfWork, new FixedTimeProvider(TestData.Now))
            .ExecuteAsync(new GetVehiclesInDto(UserId));

        Assert.Equal(["active-new", "active-old", "sold-new", "sold-old", "copy-new", "copy-old"], cards.Select(card => card.Nickname));
        Assert.Equal([VehicleCardKind.Vehicle, VehicleCardKind.Vehicle, VehicleCardKind.Vehicle, VehicleCardKind.Vehicle, VehicleCardKind.SoldCopy, VehicleCardKind.SoldCopy],
            cards.Select(card => card.Kind));
        Assert.All(cards.Skip(2), card => Assert.Equal(VehicleStatus.Sold, card.Status));
    }

    [Fact]
    public async Task An_expired_sale_is_listed_as_active_and_saved()
    {
        var expired = Owned("expired", TestData.Now.AddDays(-50), soldAt: TestData.Now.AddDays(-31), expiresAt: TestData.Now.AddDays(-1));
        ownerships.GetAllOwnedAsync(UserId, Arg.Any<CancellationToken>()).Returns([expired]);

        var cards = await new GetVehiclesUseCase(ownerships, copies, Reader(), unitOfWork, new FixedTimeProvider(TestData.Now))
            .ExecuteAsync(new GetVehiclesInDto(UserId));

        Assert.Equal(VehicleStatus.Active, Assert.Single(cards).Status);
        await unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task The_copy_is_read_only_for_its_seller_and_looks_unknown_to_anyone_else()
    {
        var copy = Copy("سيارة البائع", TestData.Now.AddDays(-3));
        copies.GetOwnedAsync(copy.Id, UserId, Arg.Any<CancellationToken>()).Returns(copy);

        var details = await new GetSoldVehicleCopyUseCase(copies, Reader()).ExecuteAsync(new GetSoldVehicleCopyInDto(UserId, copy.Id));
        var error = await TestData.ThrowsAppException(() =>
            new GetSoldVehicleCopyUseCase(copies, Reader()).ExecuteAsync(new GetSoldVehicleCopyInDto(Guid.NewGuid(), copy.Id)));

        Assert.Equal("سيارة البائع", details.Nickname);
        Assert.Equal(TestData.Now.AddDays(-3), details.MarkedSoldAt);
        Assert.Equal(VehicleErrorCodes.VehicleNotFound, error.Code);
    }

    [Fact]
    public async Task The_copy_shape_carries_nothing_about_the_buyer_or_the_code()
    {
        var names = typeof(SoldVehicleCopyOutDto).GetProperties().Select(property => property.Name).ToList();

        Assert.DoesNotContain(names, name => name.Contains("Buyer", StringComparison.OrdinalIgnoreCase)
            || name.Contains("Owner", StringComparison.OrdinalIgnoreCase)
            || name.Contains("TransferCode", StringComparison.OrdinalIgnoreCase)
            || name.Contains("User", StringComparison.OrdinalIgnoreCase));
        await Task.CompletedTask;
    }

    [Fact]
    public async Task Deleting_the_copy_removes_only_the_seller_copy()
    {
        var copy = Copy("x", TestData.Now);
        copies.GetOwnedAsync(copy.Id, UserId, Arg.Any<CancellationToken>()).Returns(copy);

        await new DeleteSoldVehicleCopyUseCase(copies, unitOfWork).ExecuteAsync(new DeleteSoldVehicleCopyInDto(UserId, copy.Id));

        copies.Received(1).Remove(copy);
        await unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Deleting_someone_else_copy_does_nothing_and_reveals_nothing()
    {
        await new DeleteSoldVehicleCopyUseCase(copies, unitOfWork).ExecuteAsync(new DeleteSoldVehicleCopyInDto(UserId, Guid.NewGuid()));

        copies.DidNotReceiveWithAnyArgs().Remove(default!);
        await unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync();
    }
}

/// <summary>Making a unique transfer code (D-73, D-76).</summary>
public sealed class TransferCodeIssuerTests
{
    private readonly IVehicleRepository vehicles = Substitute.For<IVehicleRepository>();
    private readonly ISecretGenerator generator = Substitute.For<ISecretGenerator>();
    private readonly ISecretHasher hasher = Substitute.For<ISecretHasher>();

    public TransferCodeIssuerTests()
    {
        hasher.Hash(Arg.Any<string>()).Returns(callInfo => $"HASH-{callInfo.Arg<string>()}");
    }

    [Fact]
    public async Task A_free_code_is_returned_with_its_hash_and_30_days()
    {
        generator.GenerateOneTimeCode().Returns("11112222");

        var issued = await new TransferCodeIssuer(vehicles, generator, hasher).IssueAsync(TestData.Now);

        Assert.Equal("11112222", issued.Code);
        Assert.Equal("HASH-11112222", issued.Hash);
        Assert.Equal(TestData.Now.AddDays(30), issued.ExpiresAt);
    }

    [Fact]
    public async Task A_code_in_use_is_drawn_again()
    {
        generator.GenerateOneTimeCode().Returns("11112222", "33334444");
        vehicles.IsTransferCodeHashInUseAsync("HASH-11112222", Arg.Any<CancellationToken>()).Returns(true);

        var issued = await new TransferCodeIssuer(vehicles, generator, hasher).IssueAsync(TestData.Now);

        Assert.Equal("33334444", issued.Code);
    }

    [Fact]
    public async Task Five_codes_in_use_in_a_row_stop_with_an_error()
    {
        generator.GenerateOneTimeCode().Returns("11112222");
        vehicles.IsTransferCodeHashInUseAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(true);

        await Assert.ThrowsAsync<InvalidOperationException>(() => new TransferCodeIssuer(vehicles, generator, hasher).IssueAsync(TestData.Now));

        generator.Received(5).GenerateOneTimeCode();
    }
}
