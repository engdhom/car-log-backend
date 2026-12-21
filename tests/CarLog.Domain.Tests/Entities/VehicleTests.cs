using CarLog.Domain.Entities;
using CarLog.Domain.Enums;
using CarLog.Domain.ValueObjects;

namespace CarLog.Domain.Tests.Entities;

/// <summary>The vehicle life cycle: create, edit, sale, code, expiry, cancel and hand-over (FR-8, FR-11, FR-14).</summary>
public sealed class VehicleTests
{
    private static readonly DateTime Now = new(2026, 12, 21, 10, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime CodeExpiresAt = Now.AddDays(30);

    internal static VehicleData SampleData(string? nickname = "سيارة العائلة") => new(
        Guid.NewGuid(), null, Guid.NewGuid(), null, 2024, "ابح", "1234", VehicleColor.Silver, null, nickname,
        "1HGCM82633A004352", 125_400, EngineType.Petrol, FuelGrade.Octane91);

    private static Vehicle SoldVehicle()
    {
        var vehicle = Vehicle.Create(SampleData());
        vehicle.MarkSold("HASH-1", CodeExpiresAt, Now);
        return vehicle;
    }

    [Fact]
    public void A_new_vehicle_is_active_with_every_detail_and_no_sale()
    {
        var data = SampleData();

        var vehicle = Vehicle.Create(data);

        Assert.Equal(VehicleStatus.Active, vehicle.Status);
        Assert.Equal(data.MakeId, vehicle.MakeId);
        Assert.Equal(data.ModelId, vehicle.ModelId);
        Assert.Equal(data.ModelYear, vehicle.ModelYear);
        Assert.Equal("ابح", vehicle.PlateLetters);
        Assert.Equal("1234", vehicle.PlateDigits);
        Assert.Equal(VehicleColor.Silver, vehicle.Color);
        Assert.Equal("سيارة العائلة", vehicle.Nickname);
        Assert.Equal("1HGCM82633A004352", vehicle.Vin);
        Assert.Equal(125_400, vehicle.OdometerKm);
        Assert.Equal(EngineType.Petrol, vehicle.EngineType);
        Assert.Equal(FuelGrade.Octane91, vehicle.FuelGrade);
        Assert.Null(vehicle.MarkedSoldAt);
        Assert.Null(vehicle.TransferCodeHash);
        Assert.Null(vehicle.TransferCodeExpiresAt);
        Assert.Null(vehicle.SaleExpiredNoticeAt);
    }

    [Fact]
    public void Update_replaces_every_field_including_clearing_optional_ones()
    {
        var vehicle = Vehicle.Create(SampleData());
        var data = new VehicleData(null, "شيري", null, "تيجو", 2020, "طسع", "77", VehicleColor.Other, "عنابي", null, null, null, null, null);

        vehicle.Update(data);

        Assert.Null(vehicle.MakeId);
        Assert.Equal("شيري", vehicle.MakeOtherName);
        Assert.Null(vehicle.ModelId);
        Assert.Equal("تيجو", vehicle.ModelOtherName);
        Assert.Equal("طسع", vehicle.PlateLetters);
        Assert.Equal("77", vehicle.PlateDigits);
        Assert.Equal("عنابي", vehicle.ColorOtherName);
        Assert.Null(vehicle.Nickname);
        Assert.Null(vehicle.Vin);
        Assert.Null(vehicle.OdometerKm);
        Assert.Null(vehicle.EngineType);
        Assert.Null(vehicle.FuelGrade);
    }

    [Fact]
    public void Marking_sold_keeps_the_hash_and_expiry_and_clears_an_old_notice()
    {
        var vehicle = Vehicle.Create(SampleData());
        vehicle.MarkSold("HASH-0", Now.AddDays(-1), Now.AddDays(-31));
        vehicle.ExpireSaleIfDue(Now);

        vehicle.MarkSold("HASH-1", CodeExpiresAt, Now);

        Assert.Equal(VehicleStatus.Sold, vehicle.Status);
        Assert.Equal(Now, vehicle.MarkedSoldAt);
        Assert.Equal("HASH-1", vehicle.TransferCodeHash);
        Assert.Equal(CodeExpiresAt, vehicle.TransferCodeExpiresAt);
        Assert.Null(vehicle.SaleExpiredNoticeAt);
    }

    [Fact]
    public void A_new_code_replaces_the_old_one_and_keeps_the_sale_day()
    {
        var vehicle = SoldVehicle();

        vehicle.ReplaceTransferCode("HASH-2", Now.AddDays(40));

        Assert.Equal("HASH-2", vehicle.TransferCodeHash);
        Assert.Equal(Now.AddDays(40), vehicle.TransferCodeExpiresAt);
        Assert.Equal(VehicleStatus.Sold, vehicle.Status);
        Assert.Equal(Now, vehicle.MarkedSoldAt);
    }

    [Fact]
    public void Cancelling_the_sale_returns_it_to_active_and_drops_the_code()
    {
        var vehicle = SoldVehicle();

        vehicle.CancelSale();

        Assert.Equal(VehicleStatus.Active, vehicle.Status);
        Assert.Null(vehicle.MarkedSoldAt);
        Assert.Null(vehicle.TransferCodeHash);
        Assert.Null(vehicle.TransferCodeExpiresAt);
        Assert.Equal("سيارة العائلة", vehicle.Nickname);
    }

    [Fact]
    public void The_sale_expires_exactly_at_the_expiry_time_not_before()
    {
        var vehicle = SoldVehicle();

        Assert.False(vehicle.IsSaleExpired(CodeExpiresAt.AddTicks(-1)));
        Assert.True(vehicle.IsSaleExpired(CodeExpiresAt));
    }

    [Fact]
    public void An_active_vehicle_never_counts_as_expired()
    {
        Assert.False(Vehicle.Create(SampleData()).IsSaleExpired(Now.AddYears(1)));
    }

    [Fact]
    public void Expiry_returns_it_to_active_once_and_keeps_the_notice_at_the_expiry_time()
    {
        var vehicle = SoldVehicle();

        Assert.False(vehicle.ExpireSaleIfDue(CodeExpiresAt.AddTicks(-1)));
        Assert.Equal(VehicleStatus.Sold, vehicle.Status);

        Assert.True(vehicle.ExpireSaleIfDue(CodeExpiresAt.AddDays(2)));
        Assert.Equal(VehicleStatus.Active, vehicle.Status);
        Assert.Null(vehicle.TransferCodeHash);
        Assert.Null(vehicle.TransferCodeExpiresAt);
        Assert.Equal(CodeExpiresAt, vehicle.SaleExpiredNoticeAt);

        Assert.False(vehicle.ExpireSaleIfDue(CodeExpiresAt.AddDays(3)));
    }

    [Fact]
    public void The_notice_is_cleared_after_the_seller_has_seen_it()
    {
        var vehicle = SoldVehicle();
        vehicle.ExpireSaleIfDue(CodeExpiresAt);

        vehicle.ClearSaleExpiredNotice();

        Assert.Null(vehicle.SaleExpiredNoticeAt);
    }

    [Fact]
    public void The_hand_over_keeps_every_detail_and_takes_only_the_buyer_nickname()
    {
        var vehicle = SoldVehicle();

        vehicle.CompleteTransfer("سيارتي الجديدة");

        Assert.Equal(VehicleStatus.Active, vehicle.Status);
        Assert.Equal("سيارتي الجديدة", vehicle.Nickname);
        Assert.Null(vehicle.TransferCodeHash);
        Assert.Null(vehicle.MarkedSoldAt);
        Assert.Equal("1HGCM82633A004352", vehicle.Vin);
        Assert.Equal(125_400, vehicle.OdometerKm);
        Assert.Equal("1234", vehicle.PlateDigits);
    }

    [Fact]
    public void A_buyer_without_a_nickname_does_not_inherit_the_seller_nickname()
    {
        var vehicle = SoldVehicle();

        vehicle.CompleteTransfer(null);

        Assert.Null(vehicle.Nickname);
    }
}

/// <summary>The seller's read-only copy (D-65, D-67).</summary>
public sealed class SoldVehicleCopyTests
{
    private static readonly DateTime SoldAt = new(2026, 12, 21, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void The_copy_holds_the_vehicle_as_it_was_on_the_sale_day_for_the_seller()
    {
        var data = VehicleTests.SampleData();
        var vehicle = Vehicle.Create(data);
        vehicle.MarkSold("HASH", SoldAt.AddDays(30), SoldAt);
        var sellerOwnership = VehicleOwnership.Start(vehicle.Id, Guid.NewGuid());

        var copy = SoldVehicleCopy.Take(vehicle, sellerOwnership);

        Assert.Equal(sellerOwnership.Id, copy.VehicleOwnershipId);
        Assert.Equal(sellerOwnership.OwnerUserId, copy.OwnerUserId);
        Assert.Equal(SoldAt, copy.MarkedSoldAt);
        Assert.Equal(data.MakeId, copy.MakeId);
        Assert.Equal(data.ModelId, copy.ModelId);
        Assert.Equal(data.ModelYear, copy.ModelYear);
        Assert.Equal("ابح", copy.PlateLetters);
        Assert.Equal("1234", copy.PlateDigits);
        Assert.Equal(data.Color, copy.Color);
        Assert.Equal("سيارة العائلة", copy.Nickname);
        Assert.Equal(data.Vin, copy.Vin);
        Assert.Equal(data.OdometerKm, copy.OdometerKm);
        Assert.Equal(data.EngineType, copy.EngineType);
        Assert.Equal(data.FuelGrade, copy.FuelGrade);
    }

    [Fact]
    public void Later_changes_to_the_vehicle_do_not_reach_the_copy()
    {
        var vehicle = Vehicle.Create(VehicleTests.SampleData());
        vehicle.MarkSold("HASH", SoldAt.AddDays(30), SoldAt);
        var copy = SoldVehicleCopy.Take(vehicle, VehicleOwnership.Start(vehicle.Id, Guid.NewGuid()));

        vehicle.CompleteTransfer("الجديدة");
        vehicle.Update(VehicleTests.SampleData(nickname: "بعد البيع") with { OdometerKm = 200_000 });

        Assert.Equal("سيارة العائلة", copy.Nickname);
        Assert.Equal(125_400, copy.OdometerKm);
    }

    [Fact]
    public void A_vehicle_that_is_not_marked_sold_cannot_be_copied()
    {
        var vehicle = Vehicle.Create(VehicleTests.SampleData());

        Assert.Throws<InvalidOperationException>(() => SoldVehicleCopy.Take(vehicle, VehicleOwnership.Start(vehicle.Id, Guid.NewGuid())));
    }
}

/// <summary>Ownership periods (FR-12, FR-14).</summary>
public sealed class VehicleOwnershipTests
{
    [Fact]
    public void A_new_ownership_is_open()
    {
        var vehicleId = Guid.NewGuid();
        var ownerId = Guid.NewGuid();

        var ownership = VehicleOwnership.Start(vehicleId, ownerId);

        Assert.Equal(vehicleId, ownership.VehicleId);
        Assert.Equal(ownerId, ownership.OwnerUserId);
        Assert.Null(ownership.EndedAt);
        Assert.Null(ownership.EndReason);
    }

    [Theory]
    [InlineData(VehicleOwnershipEndReason.Sold)]
    [InlineData(VehicleOwnershipEndReason.Deleted)]
    public void Ending_records_the_time_and_reason(VehicleOwnershipEndReason reason)
    {
        var ownership = VehicleOwnership.Start(Guid.NewGuid(), Guid.NewGuid());
        var now = new DateTime(2026, 12, 21, 10, 0, 0, DateTimeKind.Utc);

        ownership.End(reason, now);

        Assert.Equal(now, ownership.EndedAt);
        Assert.Equal(reason, ownership.EndReason);
    }
}
