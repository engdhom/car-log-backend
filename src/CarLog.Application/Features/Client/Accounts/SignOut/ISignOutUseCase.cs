using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.Accounts.SignOut.Dto;

namespace CarLog.Application.Features.Client.Accounts.SignOut;

/// <summary>
/// Ends the session of the given refresh token on the server; other devices stay signed in (FR-4).
/// </summary>
public interface ISignOutUseCase : IUseCase<SignOutInDto, SignOutOutDto>;
