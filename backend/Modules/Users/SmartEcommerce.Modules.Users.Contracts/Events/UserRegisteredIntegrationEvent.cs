namespace SmartEcommerce.Modules.Users.Contracts.Events;

public sealed record UserRegisteredIntegrationEvent(Guid UserId,
                                                    string IdentityId,
                                                    string Email,
                                                    string FirstName,
                                                    string LastName) : IntegrationEvent;
