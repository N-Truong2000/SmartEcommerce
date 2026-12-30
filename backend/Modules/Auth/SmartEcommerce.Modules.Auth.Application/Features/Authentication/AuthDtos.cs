namespace SmartEcommerce.Modules.Auth.Application.Features.Authentication;

public sealed record LoginRequest(string Email,
                                  string Password);

public sealed record LogoutRequest(string RefreshToken);

public sealed record AuthTokenResponse(string AccessToken,
                                       string RefreshToken,
                                       int ExpiresIn,
                                       int RefreshExpiresIn,
                                       string TokenType);
