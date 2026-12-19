
namespace Application.Users.GetById;

using Application.Abstractions.Messaging;

public sealed record GetUserByIdQuery(Guid UserId) : IQuery<UserResponse>;
