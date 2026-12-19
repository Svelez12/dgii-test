namespace Web.Api.Endpoints.Auth;

using Application.Abstractions.Data;
using Microsoft.EntityFrameworkCore;
using Web.Api.Extensions;

internal sealed class Logout : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/logout", async (
            HttpContext httpContext,
            IApplicationDbContext dbContext,
            CancellationToken cancellationToken) =>
        {
            if (httpContext.Request.Cookies.TryGetValue(AuthenticationExtensions.RefreshCookieName, out string? refreshToken) &&
                !string.IsNullOrWhiteSpace(refreshToken))
            {
                await dbContext.RefreshTokens
                    .Where(rt => rt.Token == refreshToken)
                    .ExecuteDeleteAsync(cancellationToken);
            }

            AuthCookies.Delete(httpContext);
            return Results.NoContent();
        }).AllowAnonymous();
    }
}
