namespace SmartEcommerce.Modules.Users.Application.Features.Users;

<<<<<<< HEAD
public sealed record UpdateCurrentUserProfileCommand(
    string FirstName,
    string LastName) : ICommand<UserResponse>;

public sealed class UpdateCurrentUserProfileCommandHandler(
    IUsersDbContext dbContext,
    ICurrentUser currentUser,
    ICacheService cacheService,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<UpdateCurrentUserProfileCommand, UserResponse>
{
    public async Task<Result<UserResponse>> Handle(
        UpdateCurrentUserProfileCommand request,
        CancellationToken cancellationToken)
=======
public sealed record UpdateCurrentUserProfileCommand(string FirstName,
                                                     string LastName) : ICommand<UserResponse>;

public sealed class UpdateCurrentUserProfileCommandHandler(IUsersDbContext dbContext,
                                                           ICurrentUser currentUser,
                                                           ICacheService cacheService,
                                                           IDateTimeProvider dateTimeProvider) : ICommandHandler<UpdateCurrentUserProfileCommand, UserResponse>
{
    public async Task<Result<UserResponse>> Handle(UpdateCurrentUserProfileCommand request,
                                                   CancellationToken cancellationToken)
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)
    {
        if (!currentUser.IsAuthenticated || string.IsNullOrWhiteSpace(currentUser.IdentityId))
        {
            return UserErrors.Unauthorized;
        }

        var user = await dbContext.Users
            .FirstOrDefaultAsync(u => u.IdentityId == currentUser.IdentityId, cancellationToken);

        if (user is null)
        {
            return UserErrors.NotFoundByIdentity(currentUser.IdentityId);
        }

        var updateResult = user.UpdateProfile(request.FirstName, request.LastName, dateTimeProvider.UtcNow);
        if (updateResult.IsFailure)
        {
            return updateResult.Error;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        await cacheService.RemoveAsync(UserMapping.UserByIdCacheKey(user.Id), cancellationToken);

        return user.ToResponse(currentUser.Roles);
    }
}
