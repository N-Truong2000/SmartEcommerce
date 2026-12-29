using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using SmartEcommerce.Common.Domain.Results;
using SmartEcommerce.Common.Infrastructure.Auth;
using SmartEcommerce.Modules.Users.Domain.Users;

namespace SmartEcommerce.Modules.Users.Infrastructure.Identity;

internal sealed class KeycloakAdminClient(
    HttpClient httpClient,
    IOptions<KeycloakOptions> options)
{
    private readonly KeycloakOptions _options = options.Value;

    public async Task<Result<string>> RegisterUserAsync(
        UserRepresentation user,
        CancellationToken cancellationToken = default)
    {
        var adminUsersUrl = _options.ResolveAdminUsersUrl();
        if (string.IsNullOrWhiteSpace(adminUsersUrl))
        {
            return UserErrors.IdentityProviderFailure("Keycloak AdminUrl or Authority is not configured.");
        }

        using var response = await httpClient.PostAsJsonAsync(adminUsersUrl, user, cancellationToken);

        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            return UserErrors.EmailAlreadyExists(user.Email);
        }

        if (!response.IsSuccessStatusCode)
        {
            return UserErrors.IdentityProviderFailure(
                $"Keycloak user registration failed with status code {(int)response.StatusCode}.");
        }

        var locationHeader = response.Headers.Location?.PathAndQuery;
        if (string.IsNullOrWhiteSpace(locationHeader))
        {
            return UserErrors.IdentityProviderFailure("Keycloak did not return a Location header for the created user.");
        }

        const string usersSegment = "users/";
        var index = locationHeader.IndexOf(usersSegment, StringComparison.OrdinalIgnoreCase);
        if (index < 0)
        {
            return UserErrors.IdentityProviderFailure("Could not parse Keycloak identity ID from Location header.");
        }

        var identityId = locationHeader[(index + usersSegment.Length)..].Trim('/');
        return string.IsNullOrWhiteSpace(identityId)
            ? UserErrors.IdentityProviderFailure("Keycloak returned an empty identity ID.")
            : identityId;
    }
}
