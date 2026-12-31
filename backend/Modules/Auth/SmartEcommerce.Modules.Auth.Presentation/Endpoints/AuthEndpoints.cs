namespace SmartEcommerce.Modules.Auth.Presentation.Endpoints;

internal sealed class AuthEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var v1Group = app.MapGroup("/auth")
            .WithTags("Auth")
            .MapToApiVersion(1.0);

        v1Group.MapPost("/login", Login)
            .AllowAnonymous()
            .WithName("Login")
            .WithSummary("Authenticate a user with Keycloak via ROPC (Deprecated — use v2 Authorization Code Flow)")
            .WithValidation<LoginRequest>()
            .Deprecated("Uses legacy OAuth2 Resource Owner Password Credentials (ROPC). Migrate to v2 Authorization Code Flow + PKCE (/api/v2/auth/login).");

        v1Group.MapPost("/logout", Logout)
            .AllowAnonymous()
            .WithName("Logout")
            .WithSummary("Revoke the user's Keycloak refresh token session")
            .WithValidation<LogoutRequest>()
            .Stable();

        var v2Group = app.MapGroup("/auth")
            .WithTags("Auth")
            .MapToApiVersion(2.0);

        v2Group.MapGet("/login", GetAuthorizationUrlV2)
            .AllowAnonymous()
            .WithName("GetAuthorizationUrlV2")
            .WithSummary("Build a Keycloak Authorization Code Flow (+ PKCE) login URL")
            .Stable();

        v2Group.MapPost("/login", LoginV2)
            .AllowAnonymous()
            .WithName("LoginV2")
            .WithSummary("Exchange an OAuth2 authorization code (+ PKCE verifier) for access/refresh tokens")
            .WithValidation<AuthorizationCodeLoginRequest>()
            .Stable();

        v2Group.MapPost("/logout", Logout)
            .AllowAnonymous()
            .WithName("LogoutV2")
            .WithSummary("Revoke the user's Keycloak refresh token session")
            .WithValidation<LogoutRequest>()
            .Stable();
    }

    private static async Task<Results<Ok<AuthTokenResponse>, ProblemHttpResult>> Login(LoginRequest request,
                                                                                       IMessageBus bus,
                                                                                       CancellationToken cancellationToken)
    {
        var result = await bus.InvokeAsync<Result<AuthTokenResponse>>(
            new LoginCommand(request.Email, request.Password),
            cancellationToken);
        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : ApiResults.Problem(result);
    }

    private static async Task<Results<Ok<AuthorizationUrlResponse>, ProblemHttpResult>> GetAuthorizationUrlV2(string redirectUri,
                                                                                                              IMessageBus bus,
                                                                                                              string? codeChallenge = null,
                                                                                                              string? codeChallengeMethod = null,
                                                                                                              string? state = null,
                                                                                                              string? scope = null,
                                                                                                              string? idpHint = null,
                                                                                                              CancellationToken cancellationToken = default)
    {
        var result = await bus.InvokeAsync<Result<AuthorizationUrlResponse>>(
            new GetAuthorizationUrlQuery(
                redirectUri,
                codeChallenge,
                codeChallengeMethod,
                state,
                scope,
                idpHint),
            cancellationToken);
        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : ApiResults.Problem(result);
    }

    private static async Task<Results<Ok<AuthTokenResponse>, ProblemHttpResult>> LoginV2(AuthorizationCodeLoginRequest request,
                                                                                         IMessageBus bus,
                                                                                         CancellationToken cancellationToken)
    {
        var result = await bus.InvokeAsync<Result<AuthTokenResponse>>(
            new ExchangeAuthorizationCodeCommand(
                request.Code,
                request.RedirectUri,
                request.CodeVerifier),
            cancellationToken);
        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : ApiResults.Problem(result);
    }

    private static async Task<Results<NoContent, ProblemHttpResult>> Logout(LogoutRequest request,
                                                                            IMessageBus bus,
                                                                            CancellationToken cancellationToken)
    {
        var result = await bus.InvokeAsync<Result>(
            new LogoutCommand(request.RefreshToken),
            cancellationToken);
        return result.IsSuccess
            ? TypedResults.NoContent()
            : ApiResults.Problem(result);
    }
}
