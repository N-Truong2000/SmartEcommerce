namespace SmartEcommerce.Modules.Auth.Application.Features.Authentication;

public sealed record LoginRequest(string Email,
                                  string Password);

public sealed record AuthorizationCodeLoginRequest(string Code,
                                                   string RedirectUri,
                                                   string? CodeVerifier = null);

public sealed record AuthorizationUrlResponse(string AuthorizationUrl,
                                              string State);

public sealed record LogoutRequest(string RefreshToken);

public sealed record AuthTokenResponse(string AccessToken,
                                       string RefreshToken,
                                       int ExpiresIn,
                                       int RefreshExpiresIn,
                                       string TokenType);
