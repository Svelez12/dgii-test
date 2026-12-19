namespace Web.Api.Endpoints.Auth;

using Web.Api.Extensions;

internal static class AuthCookies
{
    private const int RefreshDays = 7;

    internal static DateTime Append(HttpContext httpContext, IConfiguration configuration, string accessToken, string refreshToken)
    {
        int minutos = configuration.GetValue<int>("Jwt:ExpirationInMinutes", 60);
        if (minutos <= 0)
        {
            minutos = 60;
        }

        DateTime accessExpires = DateTime.UtcNow.AddMinutes(minutos);
        DateTime refreshExpires = DateTime.UtcNow.AddDays(RefreshDays);

        httpContext.Response.Cookies.Append(
            AuthenticationExtensions.AuthCookieName,
            accessToken,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = accessExpires,
                Path = "/api"
            });

        httpContext.Response.Cookies.Append(
            AuthenticationExtensions.RefreshCookieName,
            refreshToken,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = refreshExpires,
                Path = "/api/auth"
            });

        return accessExpires;
    }

    internal static void Delete(HttpContext httpContext)
    {
        httpContext.Response.Cookies.Delete(
            AuthenticationExtensions.AuthCookieName,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Path = "/api"
            });

        httpContext.Response.Cookies.Delete(
            AuthenticationExtensions.RefreshCookieName,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Path = "/api/auth"
            });
    }
}
