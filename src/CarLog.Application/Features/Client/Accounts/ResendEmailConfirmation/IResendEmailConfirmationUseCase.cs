using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.Accounts.ResendEmailConfirmation.Dto;

namespace CarLog.Application.Features.Client.Accounts.ResendEmailConfirmation;

/// <summary>
/// Asks for a new email confirmation code (FR-2).
/// </summary>
public interface IResendEmailConfirmationUseCase : IUseCase<ResendEmailConfirmationInDto, ResendEmailConfirmationOutDto>;
