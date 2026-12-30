namespace SmartEcommerce.Modules.Users.Infrastructure.Identity;

internal sealed record UserRepresentation(string Username,
                                          string Email,
                                          string FirstName,
                                          string LastName,
                                          bool EmailVerified,
                                          bool Enabled,
                                          CredentialRepresentation[] Credentials);

internal sealed record CredentialRepresentation(string Type,
                                                string Value,
                                                bool Temporary);

internal sealed class KeycloakTokenResponse
{
    [JsonPropertyName("access_token")]
    public string AccessToken { get; init; } = string.Empty;
}
