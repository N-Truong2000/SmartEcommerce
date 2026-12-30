namespace SmartEcommerce.Modules.Users.Presentation.Endpoints;

internal sealed class UserEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/users")
            .WithTags("Users")
            .MapToApiVersion(1.0);

        group.MapPost("/register", Register)
            .AllowAnonymous()
            .WithName("RegisterUser")
            .WithSummary("Register a new user in Keycloak and local Users module")
            .WithValidation<RegisterUserRequest>();

        group.MapGet("/me", GetCurrentUser)
            .RequireAuthorization()
            .WithName("GetCurrentUser")
            .WithSummary("Get or auto-sync the authenticated Keycloak user profile");

        group.MapPut("/me", UpdateCurrentUserProfile)
            .RequireAuthorization()
            .WithName("UpdateCurrentUserProfile")
            .WithSummary("Update the authenticated user's profile")
            .WithValidation<UpdateUserProfileRequest>();

        group.MapGet("/{id:guid}", GetById)
            .RequireAuthorization()
            .WithName("GetUserById")
            .WithSummary("Get user profile by ID");
    }

    private static async Task<Results<Created<UserResponse>, ProblemHttpResult>> Register(
        RegisterUserRequest request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new RegisterUserCommand(request.Email, request.Password, request.FirstName, request.LastName),
            cancellationToken);
        return result.IsSuccess
            ? TypedResults.Created($"/api/v1/users/{result.Value.Id}", result.Value)
            : ApiResults.Problem(result);
    }

    private static async Task<Results<Ok<UserResponse>, ProblemHttpResult>> GetCurrentUser(
        ISender sender,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetCurrentUserQuery(), cancellationToken);
        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : ApiResults.Problem(result);
    }

    private static async Task<Results<Ok<UserResponse>, ProblemHttpResult>> UpdateCurrentUserProfile(
        UpdateUserProfileRequest request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new UpdateCurrentUserProfileCommand(request.FirstName, request.LastName),
            cancellationToken);
        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : ApiResults.Problem(result);
    }

    private static async Task<Results<Ok<UserResponse>, ProblemHttpResult>> GetById(
        Guid id,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetUserByIdQuery(id), cancellationToken);
        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : ApiResults.Problem(result);
    }
}
