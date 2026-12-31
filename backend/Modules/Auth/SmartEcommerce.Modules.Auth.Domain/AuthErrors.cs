namespace SmartEcommerce.Modules.Auth.Domain;

public static class AuthErrors
{
    public static readonly Error InvalidCredentials =
        Error.Unauthorized("Auth.InvalidCredentials", "Invalid email or password.");

    public static readonly Error UserInactive =
        Error.Forbidden("Auth.UserInactive", "This user account is inactive.");

    public static readonly Error InvalidAuthorizationCode =
        Error.Unauthorized("Auth.InvalidAuthorizationCode", "The authorization code is invalid or expired.");

    public static readonly Error InvalidRedirectUri =
        Error.Validation("Auth.InvalidRedirectUri", "Redirect URI must be a valid HTTP or HTTPS absolute URL.");

    public static readonly Error InvalidCodeChallengeMethod =
        Error.Validation("Auth.InvalidCodeChallengeMethod", "PKCE code_challenge_method must be 'S256' or 'plain'.");

    public static Error IdentityProviderFailure(string detail) =>
        Error.Failure("Auth.IdentityProviderFailure", detail);
}
