namespace CarLog.Application.Features.Client.Vehicles.Common.Dto;

/// <summary>
/// A Saudi plate (D-48): letters in Arabic without spaces, digits in Western digits.
/// </summary>
/// <param name="Letters">The 1 to 3 plate letters.</param>
/// <param name="Digits">The 1 to 4 plate digits.</param>
public sealed record PlateDto(string? Letters, string? Digits);
