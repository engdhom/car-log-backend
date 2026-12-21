using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.Vehicles.RenewTransferCode.Dto;

namespace CarLog.Application.Features.Client.Vehicles.RenewTransferCode;

/// <summary>
/// Replaces the transfer code of a sold vehicle; the old one stops at once (FR-14).
/// </summary>
public interface IRenewTransferCodeUseCase : IUseCase<RenewTransferCodeInDto, RenewTransferCodeOutDto>;
