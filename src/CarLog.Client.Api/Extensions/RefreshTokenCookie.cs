namespace CarLog.Client.Api.Extensions;

/// <summary>
/// Carries the website's refresh token in an HttpOnly cookie, so page scripts can never read it (A4, Q-17).
/// The mobile app does not send the client header and keeps the token in the JSON body.
/// </summary>
internal static class RefreshTokenCookie
{
    /// <summary>The header the website sends on sign-in, refresh and sign-out.</summary>
    public const string ClientTypeHeader = "X-Client-Type";

    /// <summary>The header value of the website.</summary>
    public const string WebClientType = "web";

    /// <summary>The cookie name.</summary>
    public const string CookieName = "carlog_refresh_token";

    /// <summary>The cookie is sent only to the account routes that need it.</summary>
    private const string CookiePath = "/api/accounts";

    /// <summary>True when the request comes from the website.</summary>
    public static bool IsWebClient(HttpRequest request) =>
        string.Equals(request.Headers[ClientTypeHeader], WebClientType, StringComparison.OrdinalIgnoreCase);

    /// <summary>Returns the refresh token in the cookie, or null.</summary>
    public static string? Read(HttpRequest request) => request.Cookies[CookieName];

    /// <summary>Stores the token in an HttpOnly, Secure, SameSite=Strict cookie that ends with the token.</summary>
    public static void Write(HttpResponse response, string refreshToken, DateTime expiresAt) =>
        response.Cookies.Append(CookieName, refreshToken, CreateOptions(expiresAt));

    /// <summary>Removes the cookie from the browser.</summary>
    public static void Delete(HttpResponse response) =>
        response.Cookies.Delete(CookieName, CreateOptions(expiresAt: null));

    /// <summary>The same attributes for writing and deleting, so the browser matches the cookie.</summary>
    private static CookieOptions CreateOptions(DateTime? expiresAt) => new()
    {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.Strict,
        Path = CookiePath,
        Expires = expiresAt is null ? null : new DateTimeOffset(expiresAt.Value, TimeSpan.Zero),
        IsEssential = true
    };
}
