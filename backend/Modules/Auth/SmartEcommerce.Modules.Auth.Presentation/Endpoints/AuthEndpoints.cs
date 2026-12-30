namespace SmartEcommerce.Modules.Auth.Presentation.Endpoints;

internal sealed class AuthEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth")
            .WithTags("Auth")
            .MapToApiVersion(1.0);

        group.MapPost("/login", Login)
            .AllowAnonymous()
            .WithName("Login")
            .WithSummary("Authenticate a user with Keycloak and return access/refresh tokens")
            .WithValidation<LoginRequest>();

        group.MapPost("/logout", Logout)
            .AllowAnonymous()
            .WithName("Logout")
            .WithSummary("Revoke the user's Keycloak refresh token session")
            .WithValidation<LogoutRequest>();
    }

    private static async Task<Results<Ok<AuthTokenResponse>, ProblemHttpResult>> Login(
        LoginRequest request,
        IAuthService authService,
        CancellationToken cancellationToken)
    {
        var result = await authService.LoginAsync(request, cancellationToken);
        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : ApiResults.Problem(result);
    }

    private static async Task<Results<NoContent, ProblemHttpResult>> Logout(
        LogoutRequest request,
        IAuthService authService,
        CancellationToken cancellationToken)
    {
        var result = await authService.LogoutAsync(request, cancellationToken);
        return result.IsSuccess
            ? TypedResults.NoContent()
            : ApiResults.Problem(result);
    }
}
