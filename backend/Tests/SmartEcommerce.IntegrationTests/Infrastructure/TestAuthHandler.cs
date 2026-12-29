using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace SmartEcommerce.IntegrationTests.Infrastructure;

public sealed class TestAuthHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "TestKeycloak";
    public const string IdentityIdHeader = "X-Test-User-Id";
    public const string EmailHeader = "X-Test-User-Email";
    public const string FirstNameHeader = "X-Test-User-FirstName";
    public const string LastNameHeader = "X-Test-User-LastName";
    public const string RolesHeader = "X-Test-User-Roles";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(IdentityIdHeader, out var identityIdValues) ||
            string.IsNullOrWhiteSpace(identityIdValues.ToString()))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var identityId = identityIdValues.ToString();
        var email = Request.Headers.TryGetValue(EmailHeader, out var emailVal)
            ? emailVal.ToString()
            : $"{identityId}@example.com";
        var firstName = Request.Headers.TryGetValue(FirstNameHeader, out var firstNameVal)
            ? firstNameVal.ToString()
            : "Test";
        var lastName = Request.Headers.TryGetValue(LastNameHeader, out var lastNameVal)
            ? lastNameVal.ToString()
            : "User";

        var claims = new List<Claim>
        {
            new("sub", identityId),
            new("email", email),
            new("preferred_username", email),
            new("given_name", firstName),
            new("family_name", lastName)
        };

        if (Request.Headers.TryGetValue(RolesHeader, out var rolesVal) &&
            !string.IsNullOrWhiteSpace(rolesVal.ToString()))
        {
            var roles = rolesVal.ToString()
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var realmAccessJson = JsonSerializer.Serialize(new { roles });
            claims.Add(new Claim("realm_access", realmAccessJson));
        }

        var identity = new ClaimsIdentity(claims, SchemeName);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, SchemeName);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
