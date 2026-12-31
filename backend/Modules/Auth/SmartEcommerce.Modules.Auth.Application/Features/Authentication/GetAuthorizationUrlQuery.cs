namespace SmartEcommerce.Modules.Auth.Application.Features.Authentication;

public sealed record GetAuthorizationUrlQuery(string RedirectUri,
                                              string? CodeChallenge = null,
                                              string? CodeChallengeMethod = null,
                                              string? State = null,
                                              string? Scope = null,
                                              string? IdentityProviderHint = null) : IQuery<AuthorizationUrlResponse>;

public sealed class GetAuthorizationUrlQueryHandler(IAuthIdentityProvider authIdentityProvider) : IQueryHandler<GetAuthorizationUrlQuery, AuthorizationUrlResponse>
{
    public Task<Result<AuthorizationUrlResponse>> Handle(GetAuthorizationUrlQuery request,
                                                         CancellationToken cancellationToken)
    {
        var redirectUri = request.RedirectUri?.Trim() ?? string.Empty;
        if (!Uri.TryCreate(redirectUri, UriKind.Absolute, out var parsedRedirectUri) ||
            (parsedRedirectUri.Scheme != Uri.UriSchemeHttp && parsedRedirectUri.Scheme != Uri.UriSchemeHttps))
        {
            return Task.FromResult(Result.Failure<AuthorizationUrlResponse>(AuthErrors.InvalidRedirectUri));
        }

        var codeChallenge = request.CodeChallenge.TrimToNull();

        string? codeChallengeMethod = null;
        if (codeChallenge.IsNotNullOrWhiteSpace())
        {
            var rawMethod = request.CodeChallengeMethod.TrimToNull() ?? "S256";

            if (rawMethod.EqualsIgnoreCase("S256"))
            {
                codeChallengeMethod = "S256";
            }
            else if (rawMethod.EqualsIgnoreCase("plain"))
            {
                codeChallengeMethod = "plain";
            }
            else
            {
                return Task.FromResult(Result.Failure<AuthorizationUrlResponse>(AuthErrors.InvalidCodeChallengeMethod));
            }
        }

        var state = request.State.TrimToNull() ?? GenerateState();

        var scope = request.Scope.TrimToNull() ?? "openid profile email";

        var idpHint = request.IdentityProviderHint.TrimToNull();

        var urlResult = authIdentityProvider.BuildAuthorizationUrl(
            new AuthorizationUrlRequestModel(
                redirectUri,
                state,
                scope,
                codeChallenge,
                codeChallengeMethod,
                idpHint));

        return Task.FromResult<Result<AuthorizationUrlResponse>>(urlResult.IsSuccess
            ? new AuthorizationUrlResponse(urlResult.Value, state)
            : urlResult.Error);
    }

    private static string GenerateState() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
}
