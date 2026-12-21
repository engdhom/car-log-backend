namespace CarLog.Application.Features.Client.Accounts.SignIn.Dto;

/// <summary>
/// Input for signing in (FR-3).
/// </summary>
/// <param name="Email">The account email.</param>
/// <param name="Password">The password.</param>
public sealed record SignInInDto(string Email, string Password);
