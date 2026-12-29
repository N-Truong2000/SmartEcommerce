using SmartEcommerce.Common.Domain.Events;

namespace SmartEcommerce.Modules.Users.Domain.Users;

public sealed record UserRegisteredDomainEvent(Guid UserId, string IdentityId, string Email) : DomainEvent;
