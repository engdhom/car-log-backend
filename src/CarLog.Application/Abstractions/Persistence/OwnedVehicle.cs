using CarLog.Domain.Entities;

namespace CarLog.Application.Abstractions.Persistence;

/// <summary>
/// A vehicle with the open ownership of its current owner.
/// </summary>
/// <param name="Vehicle">The vehicle.</param>
/// <param name="Ownership">The current owner's ownership.</param>
public sealed record OwnedVehicle(Vehicle Vehicle, VehicleOwnership Ownership);
