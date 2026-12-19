
namespace Application.Users.Register;

using Application.Abstractions.Messaging;

public sealed record RegisterUserCommand(string Email, string FirstName, string LastName, string Password)
    : ICommand<Guid>;
