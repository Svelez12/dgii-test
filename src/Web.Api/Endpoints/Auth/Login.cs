namespace Web.Api.Endpoints.Auth;

using Application.Abstractions.Messaging;
using Application.Users;
using Application.Users.Login;
using SharedKernel;
using Web.Api.Infrastructure;

internal sealed class Login : IEndpoint
{
    private sealed record LoginRequest(string Email, string Password);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/login", async (
            LoginRequest request,
            HttpContext httpContext,
            IConfiguration configuration,
            ICommandHandler<LoginUserCommand, AccessTokensResponse> handler,
            CancellationToken cancellationToken) =>
        {
            string email = request.Email?.Trim() ?? string.Empty;
            string password = request.Password ?? string.Empty;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return Results.Unauthorized();
            }

            Result<AccessTokensResponse> result = await handler.Handle(
                new LoginUserCommand(email, password),
                cancellationToken);

            if (result.IsFailure)
            {
                return Results.Unauthorized();
            }

            AccessTokensResponse tokens = result.Value;
            DateTime expiraEn = AuthCookies.Append(httpContext, configuration, tokens.AccessToken, tokens.RefreshToken);

            return Results.Ok(new
            {
                token = tokens.AccessToken,
                accessToken = tokens.AccessToken,
                refreshToken = tokens.RefreshToken,
                expiraEn,
                usuario = email
            });
        })
        .AllowAnonymous()
        .RequireRateLimiting(RateLimitingPolicies.Authentication);
    }
}
