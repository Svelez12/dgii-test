
namespace Application.Users.Refresh;

using Application.Abstractions.Messaging;

public sealed record RefreshTokenCommand(string RefreshToken) : ICommand<AccessTokensResponse>;
