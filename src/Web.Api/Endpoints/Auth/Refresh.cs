namespace Web.Api.Endpoints.Auth;

using System.Text.Json;
using Application.Abstractions.Messaging;
using Application.Users;
using Application.Users.Refresh;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

internal sealed class Refresh : IEndpoint
{
    private sealed record RefreshRequest(string? RefreshToken);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/refresh", async (
            HttpContext httpContext,
            IConfiguration configuration,
            ICommandHandler<RefreshTokenCommand, AccessTokensResponse> handler,
            CancellationToken cancellationToken) =>
        {
            string? refreshToken = null;
            if (httpContext.Request.ContentLength is > 0 && httpContext.Request.HasJsonContentType())
            {
                try
                {
                    RefreshRequest? body = await httpContext.Request.ReadFromJsonAsync<RefreshRequest>(cancellationToken);
                    refreshToken = body?.RefreshToken;
                }
                catch (JsonException)
                {
                    return Results.BadRequest();
                }
            }

            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                httpContext.Request.Cookies.TryGetValue(AuthenticationExtensions.RefreshCookieName, out refreshToken);
            }

            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                AuthCookies.Delete(httpContext);
                return Results.Unauthorized();
            }

            Result<AccessTokensResponse> result = await handler.Handle(
                new RefreshTokenCommand(refreshToken),
                cancellationToken);

            if (result.IsFailure)
            {
                AuthCookies.Delete(httpContext);
                return Results.Unauthorized();
            }

            AccessTokensResponse tokens = result.Value;
            DateTime expiraEn = AuthCookies.Append(httpContext, configuration, tokens.AccessToken, tokens.RefreshToken);

            return Results.Ok(new
            {
                token = tokens.AccessToken,
                accessToken = tokens.AccessToken,
                refreshToken = tokens.RefreshToken,
                expiraEn
            });
        })
        .AllowAnonymous()
        .RequireRateLimiting(RateLimitingPolicies.Authentication);
    }
}
