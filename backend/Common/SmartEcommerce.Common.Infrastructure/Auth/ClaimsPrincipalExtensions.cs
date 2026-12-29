using System.Security.Claims;

namespace SmartEcommerce.Common.Infrastructure.Auth;

public static class ClaimsPrincipalExtensions
{
    public static string? GetIdentityId(this ClaimsPrincipal? principal) =>
        principal?.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? principal?.FindFirstValue("sub");

    public static string? GetEmail(this ClaimsPrincipal? principal) =>
        principal?.FindFirstValue(ClaimTypes.Email)
        ?? principal?.FindFirstValue("email");

    public static string? GetUsername(this ClaimsPrincipal? principal) =>
        principal?.FindFirstValue("preferred_username")
        ?? principal?.Identity?.Name;

    public static string? GetFirstName(this ClaimsPrincipal? principal) =>
        principal?.FindFirstValue(ClaimTypes.GivenName)
        ?? principal?.FindFirstValue("given_name");

    public static string? GetLastName(this ClaimsPrincipal? principal) =>
        principal?.FindFirstValue(ClaimTypes.Surname)
        ?? principal?.FindFirstValue("family_name");

    public static IReadOnlyCollection<string> GetRoles(this ClaimsPrincipal? principal)
    {
        if (principal is null)
        {
            return [];
        }

        return principal.FindAll(ClaimTypes.Role)
            .Select(c => c.Value)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }
}
