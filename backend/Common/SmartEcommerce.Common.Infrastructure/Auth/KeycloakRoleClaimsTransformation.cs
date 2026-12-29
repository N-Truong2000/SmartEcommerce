using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace SmartEcommerce.Common.Infrastructure.Auth;

internal sealed class KeycloakRoleClaimsTransformation(IOptions<KeycloakOptions> options)
    : IClaimsTransformation
{
    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        if (principal.Identity is not ClaimsIdentity identity || !identity.IsAuthenticated)
        {
            return Task.FromResult(principal);
        }

        var existingRoles = new HashSet<string>(
            identity.FindAll(ClaimTypes.Role).Select(c => c.Value),
            StringComparer.OrdinalIgnoreCase);

        AddRolesFromRealmAccess(identity, existingRoles);
        AddRolesFromResourceAccess(identity, existingRoles, options.Value.Audience);

        return Task.FromResult(principal);
    }

    private static void AddRolesFromRealmAccess(ClaimsIdentity identity, HashSet<string> existingRoles)
    {
        var realmAccess = identity.FindFirst("realm_access")?.Value;
        if (string.IsNullOrWhiteSpace(realmAccess))
        {
            return;
        }

        try
        {
            using var document = JsonDocument.Parse(realmAccess);
            if (!document.RootElement.TryGetProperty("roles", out var rolesElement) ||
                rolesElement.ValueKind != JsonValueKind.Array)
            {
                return;
            }

            foreach (var role in rolesElement.EnumerateArray())
            {
                var roleValue = role.GetString();
                if (!string.IsNullOrWhiteSpace(roleValue) && existingRoles.Add(roleValue))
                {
                    identity.AddClaim(new Claim(ClaimTypes.Role, roleValue));
                }
            }
        }
        catch (JsonException)
        {
            // Ignore malformed realm_access claim.
        }
    }

    private static void AddRolesFromResourceAccess(
        ClaimsIdentity identity,
        HashSet<string> existingRoles,
        string audience)
    {
        if (string.IsNullOrWhiteSpace(audience))
        {
            return;
        }

        var resourceAccess = identity.FindFirst("resource_access")?.Value;
        if (string.IsNullOrWhiteSpace(resourceAccess))
        {
            return;
        }

        try
        {
            using var document = JsonDocument.Parse(resourceAccess);
            if (!document.RootElement.TryGetProperty(audience, out var clientElement) ||
                !clientElement.TryGetProperty("roles", out var rolesElement) ||
                rolesElement.ValueKind != JsonValueKind.Array)
            {
                return;
            }

            foreach (var role in rolesElement.EnumerateArray())
            {
                var roleValue = role.GetString();
                if (!string.IsNullOrWhiteSpace(roleValue) && existingRoles.Add(roleValue))
                {
                    identity.AddClaim(new Claim(ClaimTypes.Role, roleValue));
                }
            }
        }
        catch (JsonException)
        {
            // Ignore malformed resource_access claim.
        }
    }
}
