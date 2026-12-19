namespace Web.Api.Endpoints.Auth;

using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

internal sealed class Me : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/auth/me", (ClaimsPrincipal user) =>
        {
            string nombre = user.FindFirstValue(ClaimTypes.Email)
                ?? user.FindFirstValue(JwtRegisteredClaimNames.Email)
                ?? user.Identity?.Name
                ?? string.Empty;
            return Results.Ok(new { usuario = nombre });
        });
    }
}
