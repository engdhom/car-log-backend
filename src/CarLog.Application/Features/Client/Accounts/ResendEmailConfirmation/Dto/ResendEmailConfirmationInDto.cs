namespace CarLog.Application.Features.Client.Accounts.ResendEmailConfirmation.Dto;

/// <summary>
/// Input for "Resend": Asks for a new email confirmation code (FR-2).
/// </summary>
/// <param name="Email">The email the code goes to.</param>
public sealed record ResendEmailConfirmationInDto(string Email);
