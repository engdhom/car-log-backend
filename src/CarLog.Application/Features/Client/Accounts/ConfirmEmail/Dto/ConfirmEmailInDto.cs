namespace CarLog.Application.Features.Client.Accounts.ConfirmEmail.Dto;

/// <summary>
/// Input for confirming an email with its code (FR-2).
/// </summary>
/// <param name="Email">The email the code was sent to.</param>
/// <param name="Code">The 8-digit code.</param>
public sealed record ConfirmEmailInDto(string Email, string Code);
