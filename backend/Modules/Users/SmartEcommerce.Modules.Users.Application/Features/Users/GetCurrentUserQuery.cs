namespace SmartEcommerce.Modules.Users.Application.Features.Users;

public sealed record GetCurrentUserQuery() : IQuery<UserResponse>;

<<<<<<< HEAD
public sealed class GetCurrentUserQueryHandler(
    IUsersDbContext dbContext,
    ICurrentUser currentUser,
    IEventBus eventBus,
    IDateTimeProvider dateTimeProvider) : IQueryHandler<GetCurrentUserQuery, UserResponse>
{
    public async Task<Result<UserResponse>> Handle(
        GetCurrentUserQuery request,
        CancellationToken cancellationToken)
=======
public sealed class GetCurrentUserQueryHandler(IUsersDbContext dbContext,
                                               ICurrentUser currentUser,
                                               IDateTimeProvider dateTimeProvider) : IQueryHandler<GetCurrentUserQuery, UserResponse>
{
    public async Task<Result<UserResponse>> Handle(GetCurrentUserQuery request,
                                                   CancellationToken cancellationToken)
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)
    {
        if (!currentUser.IsAuthenticated || string.IsNullOrWhiteSpace(currentUser.IdentityId))
        {
            return UserErrors.Unauthorized;
        }

        var identityId = currentUser.IdentityId;
        var user = await dbContext.Users
            .FirstOrDefaultAsync(u => u.IdentityId == identityId, cancellationToken);

        if (user is null)
        {
            // Just-in-time provisioning when a user authenticates directly via Keycloak
            var email = !string.IsNullOrWhiteSpace(currentUser.Email)
                ? currentUser.Email
                : $"{currentUser.Username ?? identityId}@keycloak.local";
            var firstName = !string.IsNullOrWhiteSpace(currentUser.FirstName)
                ? currentUser.FirstName
                : currentUser.Username ?? "User";
            var lastName = !string.IsNullOrWhiteSpace(currentUser.LastName)
                ? currentUser.LastName
                : "-";

            var createResult = User.Create(
                identityId,
                email,
                firstName,
                lastName,
                dateTimeProvider.UtcNow);

            if (createResult.IsFailure)
            {
                return createResult.Error;
            }

            user = createResult.Value;
            dbContext.Users.Add(user);
            await dbContext.SaveChangesAsync(cancellationToken);
<<<<<<< HEAD

            await eventBus.PublishAsync(
                new UserRegisteredIntegrationEvent(
                    user.Id,
                    user.IdentityId,
                    user.Email,
                    user.FirstName,
                    user.LastName),
                cancellationToken);
=======
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)
        }

        return user.ToResponse(currentUser.Roles);
    }
}
