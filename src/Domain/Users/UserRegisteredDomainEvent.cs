
namespace Domain.Users;

using SharedKernel;

public sealed record UserRegisteredDomainEvent(Guid UserId) : IDomainEvent;
