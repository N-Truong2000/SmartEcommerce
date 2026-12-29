using SmartEcommerce.Common.Domain.Results;

namespace SmartEcommerce.Modules.Users.Domain.Users;

public static class UserErrors
{
    public static Error NotFound(Guid userId) =>
        Error.NotFound("Users.NotFound", $"User with ID '{userId}' was not found.");

    public static Error NotFoundByIdentity(string identityId) =>
        Error.NotFound("Users.NotFoundByIdentity", $"User with identity ID '{identityId}' was not found.");

    public static Error EmailAlreadyExists(string email) =>
        Error.Conflict("Users.EmailAlreadyExists", $"A user with email '{email}' already exists.");

    public static readonly Error InvalidIdentityId =
        Error.Validation("Users.InvalidIdentityId", "Keycloak identity ID is required.");

    public static readonly Error InvalidEmail =
        Error.Validation("Users.InvalidEmail", "A valid email address is required.");

    public static readonly Error InvalidName =
        Error.Validation("Users.InvalidName", "First name and last name are required.");

    public static readonly Error Unauthorized =
        Error.Unauthorized("Users.Unauthorized", "Authenticated Keycloak user context is required.");

    public static Error IdentityProviderFailure(string detail) =>
        Error.Failure("Users.IdentityProviderFailure", detail);
}
