using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.Accounts.SignIn.Dto;

namespace CarLog.Application.Features.Client.Accounts.SignIn;

/// <summary>
/// Signs in a confirmed user with email and password (FR-3).
/// </summary>
public interface ISignInUseCase : IUseCase<SignInInDto, SignInOutDto>;
