namespace Web.Api.Endpoints.Auth;

using Application.Abstractions.Messaging;
using Application.Users.Register;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

internal sealed class Register : IEndpoint
{
    private sealed record RegisterRequest(string Email, string FirstName, string LastName, string Password);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/register", async (
            RegisterRequest request,
            ICommandHandler<RegisterUserCommand, Guid> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new RegisterUserCommand(
                request.Email?.Trim() ?? string.Empty,
                request.FirstName?.Trim() ?? string.Empty,
                request.LastName?.Trim() ?? string.Empty,
                request.Password ?? string.Empty);

            Result<Guid> result = await handler.Handle(command, cancellationToken);

            return result.Match(
                id => Results.Created($"/api/auth/users/{id}", new { id }),
                CustomResults.Problem);
        })
        .AllowAnonymous()
        .RequireRateLimiting(RateLimitingPolicies.Authentication);
    }
}
