namespace SmartEcommerce.Modules.Auth.Application.Features.Authentication;

public sealed record ExchangeAuthorizationCodeCommand(string Code,
                                                      string RedirectUri,
                                                      string? CodeVerifier = null) : ICommand<AuthTokenResponse>;

public sealed class ExchangeAuthorizationCodeCommandHandler(IAuthIdentityProvider authIdentityProvider,
                                                            IUsersModuleApi usersModuleApi) : ICommandHandler<ExchangeAuthorizationCodeCommand, AuthTokenResponse>
{
    public async Task<Result<AuthTokenResponse>> Handle(ExchangeAuthorizationCodeCommand request,
                                                        CancellationToken cancellationToken)
    {
        var tokenResult = await authIdentityProvider.ExchangeAuthorizationCodeAsync(
            new AuthCodeExchangeModel(
                request.Code.Trim(),
                request.RedirectUri.Trim(),
                request.CodeVerifier.TrimToNull()),
            cancellationToken);

        if (tokenResult.IsFailure)
        {
            return tokenResult.Error;
        }

        var token = tokenResult.Value;
        var email = TryExtractEmailFromJwt(token.AccessToken);

        if (email.IsNotNullOrWhiteSpace())
        {
            var user = await usersModuleApi.GetUserByEmailAsync(email.NormalizeLower(), cancellationToken);
            if (user is { IsActive: false })
            {
                if (token.RefreshToken.IsNotNullOrWhiteSpace())
                {
                    await authIdentityProvider.LogoutAsync(token.RefreshToken, cancellationToken);
                }

                return AuthErrors.UserInactive;
            }
        }

        return new AuthTokenResponse(
            token.AccessToken,
            token.RefreshToken,
            token.ExpiresIn,
            token.RefreshExpiresIn,
            token.TokenType);
    }

    private static string? TryExtractEmailFromJwt(string accessToken)
    {
        var parts = accessToken.Split('.');
        if (parts.Length != 3)
        {
            return null;
        }

        var payload = parts[1]
            .Replace('-', '+')
            .Replace('_', '/');

        switch (payload.Length % 4)
        {
            case 2:
                payload += "==";
                break;
            case 3:
                payload += "=";
                break;
        }

        try
        {
            var bytes = Convert.FromBase64String(payload);
            using var document = JsonDocument.Parse(bytes);
            if (document.RootElement.TryGetProperty("email", out var emailElement) &&
                emailElement.ValueKind == JsonValueKind.String)
            {
                return emailElement.GetString();
            }
        }
        catch (FormatException)
        {
            return null;
        }
        catch (JsonException)
        {
            return null;
        }

        return null;
    }
}
