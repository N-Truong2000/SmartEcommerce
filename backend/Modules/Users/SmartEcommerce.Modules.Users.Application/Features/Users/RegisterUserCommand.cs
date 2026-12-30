namespace SmartEcommerce.Modules.Users.Application.Features.Users;

public sealed record RegisterUserCommand(
    string Email,
    string Password,
    string FirstName,
    string LastName) : ICommand<UserResponse>;

public sealed class RegisterUserCommandHandler(
    IUsersDbContext dbContext,
    IIdentityProviderService identityProviderService,
    IEventBus eventBus,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<RegisterUserCommand, UserResponse>
{
    public async Task<Result<UserResponse>> Handle(
        RegisterUserCommand request,
        CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var emailExists = await dbContext.Users
            .AsNoTracking()
            .AnyAsync(u => u.Email == normalizedEmail, cancellationToken);

        if (emailExists)
        {
            return UserErrors.EmailAlreadyExists(normalizedEmail);
        }

        var identityResult = await identityProviderService.RegisterUserAsync(
            new IdentityRegistrationModel(
                normalizedEmail,
                request.Password,
                request.FirstName.Trim(),
                request.LastName.Trim()),
            cancellationToken);

        if (identityResult.IsFailure)
        {
            return identityResult.Error;
        }

        var userResult = User.Create(
            identityResult.Value,
            normalizedEmail,
            request.FirstName,
            request.LastName,
            dateTimeProvider.UtcNow);

        if (userResult.IsFailure)
        {
            return userResult.Error;
        }

        var user = userResult.Value;
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync(cancellationToken);

        await eventBus.PublishAsync(
            new UserRegisteredIntegrationEvent(
                user.Id,
                user.IdentityId,
                user.Email,
                user.FirstName,
                user.LastName),
            cancellationToken);

        return user.ToResponse([]);
    }
}
