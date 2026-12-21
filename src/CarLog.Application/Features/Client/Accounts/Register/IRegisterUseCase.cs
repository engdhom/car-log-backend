using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.Accounts.Register.Dto;

namespace CarLog.Application.Features.Client.Accounts.Register;

/// <summary>
/// Creates an unconfirmed account, or refreshes an unconfirmed one, and sends a confirmation code (FR-1).
/// </summary>
public interface IRegisterUseCase : IUseCase<RegisterInDto, RegisterOutDto>;
