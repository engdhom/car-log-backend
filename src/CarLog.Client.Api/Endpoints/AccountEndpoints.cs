using CarLog.Application.Abstractions.Identity;
using CarLog.Application.Features.Client.Accounts.ConfirmEmail;
using CarLog.Application.Features.Client.Accounts.ConfirmEmail.Dto;
using CarLog.Application.Features.Client.Accounts.GetProfile;
using CarLog.Application.Features.Client.Accounts.GetProfile.Dto;
using CarLog.Application.Features.Client.Accounts.RefreshSession;
using CarLog.Application.Features.Client.Accounts.RefreshSession.Dto;
using CarLog.Application.Features.Client.Accounts.Register;
using CarLog.Application.Features.Client.Accounts.Register.Dto;
using CarLog.Application.Features.Client.Accounts.RequestPasswordReset;
using CarLog.Application.Features.Client.Accounts.RequestPasswordReset.Dto;
using CarLog.Application.Features.Client.Accounts.ResendEmailConfirmation;
using CarLog.Application.Features.Client.Accounts.ResendEmailConfirmation.Dto;
using CarLog.Application.Features.Client.Accounts.ResendPasswordReset;
using CarLog.Application.Features.Client.Accounts.ResendPasswordReset.Dto;
using CarLog.Application.Features.Client.Accounts.ResetPassword;
using CarLog.Application.Features.Client.Accounts.ResetPassword.Dto;
using CarLog.Application.Features.Client.Accounts.SignIn;
using CarLog.Application.Features.Client.Accounts.SignIn.Dto;
using CarLog.Application.Features.Client.Accounts.SignOut;
using CarLog.Application.Features.Client.Accounts.SignOut.Dto;
using CarLog.Application.Features.Client.Accounts.UpdateProfile;
using CarLog.Application.Features.Client.Accounts.UpdateProfile.Dto;
using CarLog.Client.Api.Extensions;

namespace CarLog.Client.Api.Endpoints;

/// <summary>
/// Routes of the account feature (FR-1 to FR-7) under /api/accounts.
/// </summary>
internal static class AccountEndpoints
{
    /// <summary>Maps the anonymous and the protected account routes.</summary>
    public static IEndpointRouteBuilder MapAccountEndpoints(this IEndpointRouteBuilder routes)
    {
        // Anonymous routes, limited per IP address
        var anonymous = routes.MapGroup("/api/accounts").RequireRateLimiting(RateLimitingExtensions.AnonymousAccountPolicy);

        anonymous.MapPost("/register", async (RegisterInDto input, IRegisterUseCase useCase, CancellationToken cancellationToken) =>
            Results.Ok(await useCase.ExecuteAsync(input, cancellationToken)));

        anonymous.MapPost("/email-confirmation/confirm", async (ConfirmEmailInDto input, IConfirmEmailUseCase useCase, CancellationToken cancellationToken) =>
        {
            await useCase.ExecuteAsync(input, cancellationToken);
            return Results.NoContent();
        });

        anonymous.MapPost("/email-confirmation/resend", async (ResendEmailConfirmationInDto input, IResendEmailConfirmationUseCase useCase, CancellationToken cancellationToken) =>
            Results.Ok(await useCase.ExecuteAsync(input, cancellationToken)));

        // The website gets the refresh token in an HttpOnly cookie, the mobile app in the body (A4)
        anonymous.MapPost("/sign-in", async (SignInInDto input, HttpContext httpContext, ISignInUseCase useCase, CancellationToken cancellationToken) =>
        {
            var session = await useCase.ExecuteAsync(input, cancellationToken);
            if (!RefreshTokenCookie.IsWebClient(httpContext.Request))
            {
                return Results.Ok(session);
            }

            RefreshTokenCookie.Write(httpContext.Response, session.RefreshToken!, session.RefreshTokenExpiresAt);
            return Results.Ok(session with { RefreshToken = null });
        });

        // The token comes from the body, or from the cookie when the body has none
        anonymous.MapPost("/refresh", async (RefreshSessionInDto? input, HttpContext httpContext, IRefreshSessionUseCase useCase, CancellationToken cancellationToken) =>
        {
            var refreshToken = input?.RefreshToken ?? RefreshTokenCookie.Read(httpContext.Request) ?? string.Empty;
            var session = await useCase.ExecuteAsync(new RefreshSessionInDto(refreshToken), cancellationToken);
            if (!RefreshTokenCookie.IsWebClient(httpContext.Request))
            {
                return Results.Ok(session);
            }

            RefreshTokenCookie.Write(httpContext.Response, session.RefreshToken!, session.RefreshTokenExpiresAt);
            return Results.Ok(session with { RefreshToken = null });
        });

        // The refresh token is the proof, so sign-out works after the access token expires (Q-13)
        anonymous.MapPost("/sign-out", async (SignOutInDto? input, HttpContext httpContext, ISignOutUseCase useCase, CancellationToken cancellationToken) =>
        {
            var refreshToken = input?.RefreshToken ?? RefreshTokenCookie.Read(httpContext.Request) ?? string.Empty;
            await useCase.ExecuteAsync(new SignOutInDto(refreshToken), cancellationToken);

            // The website's cookie is removed even when the token was already invalid
            if (RefreshTokenCookie.IsWebClient(httpContext.Request))
            {
                RefreshTokenCookie.Delete(httpContext.Response);
            }

            return Results.NoContent();
        });

        anonymous.MapPost("/password-reset/request", async (RequestPasswordResetInDto input, IRequestPasswordResetUseCase useCase, CancellationToken cancellationToken) =>
        {
            await useCase.ExecuteAsync(input, cancellationToken);
            return Results.Accepted();
        });

        anonymous.MapPost("/password-reset/resend", async (ResendPasswordResetInDto input, IResendPasswordResetUseCase useCase, CancellationToken cancellationToken) =>
            Results.Ok(await useCase.ExecuteAsync(input, cancellationToken)));

        anonymous.MapPost("/password-reset/confirm", async (ResetPasswordInDto input, IResetPasswordUseCase useCase, CancellationToken cancellationToken) =>
        {
            await useCase.ExecuteAsync(input, cancellationToken);
            return Results.NoContent();
        });

        // Protected routes; the user id always comes from the access token, never from the body
        var signedIn = routes.MapGroup("/api/accounts").RequireAuthorization();

        signedIn.MapGet("/profile", async (ICurrentUser currentUser, IGetProfileUseCase useCase, CancellationToken cancellationToken) =>
            Results.Ok(await useCase.ExecuteAsync(new GetProfileInDto(currentUser.RequireUserId()), cancellationToken)));

        signedIn.MapPut("/profile", async (UpdateProfileInDto input, ICurrentUser currentUser, IUpdateProfileUseCase useCase, CancellationToken cancellationToken) =>
            Results.Ok(await useCase.ExecuteAsync(input with { UserId = currentUser.RequireUserId() }, cancellationToken)));

        return routes;
    }
}
