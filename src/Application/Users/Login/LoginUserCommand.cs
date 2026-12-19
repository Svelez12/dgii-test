
namespace Application.Users.Login;

using Application.Abstractions.Messaging;

public sealed record LoginUserCommand(string Email, string Password) : ICommand<AccessTokensResponse>;
