
namespace Application.Users.GetByEmail;

using Application.Abstractions.Messaging;

public sealed record GetUserByEmailQuery(string Email) : IQuery<UserResponse>;
