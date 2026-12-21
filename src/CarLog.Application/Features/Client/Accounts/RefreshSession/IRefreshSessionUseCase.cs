using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.Accounts.RefreshSession.Dto;

namespace CarLog.Application.Features.Client.Accounts.RefreshSession;

/// <summary>
/// Exchanges a refresh token for a new token pair, rotating the refresh token (D-8).
/// </summary>
public interface IRefreshSessionUseCase : IUseCase<RefreshSessionInDto, RefreshSessionOutDto>;
