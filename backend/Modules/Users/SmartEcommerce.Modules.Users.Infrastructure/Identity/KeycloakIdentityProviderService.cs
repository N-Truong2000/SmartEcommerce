using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SmartEcommerce.Common.Domain.Results;
using SmartEcommerce.Common.Infrastructure.Auth;
using SmartEcommerce.Modules.Users.Application.Abstractions;
using SmartEcommerce.Modules.Users.Domain.Users;

namespace SmartEcommerce.Modules.Users.Infrastructure.Identity;

internal sealed class KeycloakIdentityProviderService(
    KeycloakAdminClient keycloakAdminClient,
    IOptions<KeycloakOptions> options,
    ILogger<KeycloakIdentityProviderService> logger) : IIdentityProviderService
{
    private const string PasswordCredentialType = "password";
    private readonly KeycloakOptions _options = options.Value;

    public async Task<Result<string>> RegisterUserAsync(
        IdentityRegistrationModel user,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.ConfidentialClientId) ||
            string.IsNullOrWhiteSpace(_options.ConfidentialClientSecret))
        {
            return UserErrors.IdentityProviderFailure(
                "Keycloak admin credentials (Keycloak:ConfidentialClientId and Keycloak:ConfidentialClientSecret) are not configured.");
        }

        var representation = new UserRepresentation(
            Username: user.Email,
            Email: user.Email,
            FirstName: user.FirstName,
            LastName: user.LastName,
            EmailVerified: true,
            Enabled: true,
            Credentials:
            [
                new CredentialRepresentation(PasswordCredentialType, user.Password, Temporary: false)
            ]);

        try
        {
            return await keycloakAdminClient.RegisterUserAsync(representation, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Keycloak registration request failed for {Email}", user.Email);
            return UserErrors.IdentityProviderFailure("Unable to reach Keycloak identity provider.");
        }
        catch (InvalidOperationException ex)
        {
            logger.LogError(ex, "Keycloak configuration error during registration for {Email}", user.Email);
            return UserErrors.IdentityProviderFailure(ex.Message);
        }
    }
}
