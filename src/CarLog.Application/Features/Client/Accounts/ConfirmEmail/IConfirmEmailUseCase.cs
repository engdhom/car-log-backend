using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.Accounts.ConfirmEmail.Dto;

namespace CarLog.Application.Features.Client.Accounts.ConfirmEmail;

/// <summary>
/// Confirms an email with its one-time code (FR-2).
/// </summary>
public interface IConfirmEmailUseCase : IUseCase<ConfirmEmailInDto, ConfirmEmailOutDto>;
