using SmartEcommerce.Common.Domain.Results;

namespace SmartEcommerce.Modules.Auth.Domain;

public static class AuthErrors
{
    public static readonly Error InvalidCredentials =
        Error.Unauthorized("Auth.InvalidCredentials", "Invalid email or password.");

    public static readonly Error UserInactive =
        Error.Forbidden("Auth.UserInactive", "This user account is inactive.");

    public static Error IdentityProviderFailure(string detail) =>
        Error.Failure("Auth.IdentityProviderFailure", detail);
}
