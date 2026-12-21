using CarLog.Application.Abstractions.Identity;
using CarLog.Application.Features.Client.Vehicles.AddVehicle;
using CarLog.Application.Features.Client.Vehicles.AddVehicle.Dto;
using CarLog.Application.Features.Client.Vehicles.CancelVehicleSale;
using CarLog.Application.Features.Client.Vehicles.CancelVehicleSale.Dto;
using CarLog.Application.Features.Client.Vehicles.DeleteSoldVehicleCopy;
using CarLog.Application.Features.Client.Vehicles.DeleteSoldVehicleCopy.Dto;
using CarLog.Application.Features.Client.Vehicles.DeleteVehicle;
using CarLog.Application.Features.Client.Vehicles.DeleteVehicle.Dto;
using CarLog.Application.Features.Client.Vehicles.GetSoldVehicleCopy;
using CarLog.Application.Features.Client.Vehicles.GetSoldVehicleCopy.Dto;
using CarLog.Application.Features.Client.Vehicles.GetVehicle;
using CarLog.Application.Features.Client.Vehicles.GetVehicle.Dto;
using CarLog.Application.Features.Client.Vehicles.GetVehicleMakes;
using CarLog.Application.Features.Client.Vehicles.GetVehicleMakes.Dto;
using CarLog.Application.Features.Client.Vehicles.GetVehicleModels;
using CarLog.Application.Features.Client.Vehicles.GetVehicleModels.Dto;
using CarLog.Application.Features.Client.Vehicles.GetVehicles;
using CarLog.Application.Features.Client.Vehicles.GetVehicles.Dto;
using CarLog.Application.Features.Client.Vehicles.MarkVehicleSold;
using CarLog.Application.Features.Client.Vehicles.MarkVehicleSold.Dto;
using CarLog.Application.Features.Client.Vehicles.RenewTransferCode;
using CarLog.Application.Features.Client.Vehicles.RenewTransferCode.Dto;
using CarLog.Application.Features.Client.Vehicles.UpdateVehicle;
using CarLog.Application.Features.Client.Vehicles.UpdateVehicle.Dto;
using CarLog.Client.Api.Extensions;

namespace CarLog.Client.Api.Endpoints;

/// <summary>
/// Routes of the vehicles feature (FR-8 to FR-14): the public makes and models lists under /api/vehicle-makes,
/// and the signed-in user's vehicles under /api/vehicles.
/// </summary>
internal static class VehicleEndpoints
{
    /// <summary>Maps the vehicle routes.</summary>
    public static IEndpointRouteBuilder MapVehicleEndpoints(this IEndpointRouteBuilder routes)
    {
        // Reference lists, public (D-46)
        var makes = routes.MapGroup("/api/vehicle-makes");

        makes.MapGet("/", async (IGetVehicleMakesUseCase useCase, CancellationToken cancellationToken) =>
            Results.Ok(await useCase.ExecuteAsync(new GetVehicleMakesInDto(), cancellationToken)));

        makes.MapGet("/{makeId:guid}/models", async (Guid makeId, IGetVehicleModelsUseCase useCase, CancellationToken cancellationToken) =>
            Results.Ok(await useCase.ExecuteAsync(new GetVehicleModelsInDto(makeId), cancellationToken)));

        // The user's vehicles
        var vehicles = routes.MapGroup("/api/vehicles").RequireAuthorization();

        vehicles.MapGet("/", async (ICurrentUser currentUser, IGetVehiclesUseCase useCase, CancellationToken cancellationToken) =>
            Results.Ok(await useCase.ExecuteAsync(new GetVehiclesInDto(currentUser.RequireUserId()), cancellationToken)));

        vehicles.MapGet("/{vehicleId:guid}", async (Guid vehicleId, ICurrentUser currentUser, IGetVehicleUseCase useCase, CancellationToken cancellationToken) =>
            Results.Ok(await useCase.ExecuteAsync(new GetVehicleInDto(currentUser.RequireUserId(), vehicleId), cancellationToken)));

        // Add, cancel the user's own sale, or take over with the transfer code
        vehicles.MapPost("/", async (AddVehicleInDto input, ICurrentUser currentUser, IAddVehicleUseCase useCase, CancellationToken cancellationToken) =>
        {
            var result = await useCase.ExecuteAsync(input with { UserId = currentUser.RequireUserId() }, cancellationToken);

            return Results.Created($"/api/vehicles/{result.VehicleId}", result);
        });

        vehicles.MapPut("/{vehicleId:guid}", async (Guid vehicleId, UpdateVehicleInDto input, ICurrentUser currentUser, IUpdateVehicleUseCase useCase, CancellationToken cancellationToken) =>
            Results.Ok(await useCase.ExecuteAsync(input with { UserId = currentUser.RequireUserId(), VehicleId = vehicleId }, cancellationToken)));

        vehicles.MapDelete("/{vehicleId:guid}", async (Guid vehicleId, ICurrentUser currentUser, IDeleteVehicleUseCase useCase, CancellationToken cancellationToken) =>
        {
            await useCase.ExecuteAsync(new DeleteVehicleInDto(currentUser.RequireUserId(), vehicleId), cancellationToken);

            return Results.NoContent();
        });

        // Selling (FR-14)
        vehicles.MapPost("/{vehicleId:guid}/mark-sold", async (Guid vehicleId, ICurrentUser currentUser, IMarkVehicleSoldUseCase useCase, CancellationToken cancellationToken) =>
            Results.Ok(await useCase.ExecuteAsync(new MarkVehicleSoldInDto(currentUser.RequireUserId(), vehicleId), cancellationToken)));

        vehicles.MapPost("/{vehicleId:guid}/transfer-code", async (Guid vehicleId, ICurrentUser currentUser, IRenewTransferCodeUseCase useCase, CancellationToken cancellationToken) =>
            Results.Ok(await useCase.ExecuteAsync(new RenewTransferCodeInDto(currentUser.RequireUserId(), vehicleId), cancellationToken)));

        vehicles.MapPost("/{vehicleId:guid}/cancel-sale", async (Guid vehicleId, ICurrentUser currentUser, ICancelVehicleSaleUseCase useCase, CancellationToken cancellationToken) =>
        {
            await useCase.ExecuteAsync(new CancelVehicleSaleInDto(currentUser.RequireUserId(), vehicleId), cancellationToken);

            return Results.NoContent();
        });

        // The seller's read-only copies (D-65)
        vehicles.MapGet("/sold-copies/{copyId:guid}", async (Guid copyId, ICurrentUser currentUser, IGetSoldVehicleCopyUseCase useCase, CancellationToken cancellationToken) =>
            Results.Ok(await useCase.ExecuteAsync(new GetSoldVehicleCopyInDto(currentUser.RequireUserId(), copyId), cancellationToken)));

        vehicles.MapDelete("/sold-copies/{copyId:guid}", async (Guid copyId, ICurrentUser currentUser, IDeleteSoldVehicleCopyUseCase useCase, CancellationToken cancellationToken) =>
        {
            await useCase.ExecuteAsync(new DeleteSoldVehicleCopyInDto(currentUser.RequireUserId(), copyId), cancellationToken);

            return Results.NoContent();
        });

        return routes;
    }
}
