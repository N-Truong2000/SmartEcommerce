using Microsoft.EntityFrameworkCore;
using SmartEcommerce.Common.Application.Auth;
using SmartEcommerce.Common.Application.Caching;
using SmartEcommerce.Common.Application.Clock;
using SmartEcommerce.Common.Application.EventBus;
using SmartEcommerce.Common.Domain.Results;
using SmartEcommerce.Modules.Users.Application.Abstractions;
using SmartEcommerce.Modules.Users.Contracts.Events;
using SmartEcommerce.Modules.Users.Domain.Users;

namespace SmartEcommerce.Modules.Users.Application.Features.Users;

public sealed class UserService(
    IUsersDbContext dbContext,
    IIdentityProviderService identityProviderService,
    ICurrentUser currentUser,
    ICacheService cacheService,
    IEventBus eventBus,
    IDateTimeProvider dateTimeProvider) : IUserService
{
    private static string UserByIdCacheKey(Guid id) => $"users:{id}";

    public async Task<Result<UserResponse>> RegisterAsync(
        RegisterUserRequest request,
        CancellationToken cancellationToken = default)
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

        return MapToResponse(user, []);
    }

    public async Task<Result<UserResponse>> GetCurrentUserAsync(CancellationToken cancellationToken = default)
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

            await eventBus.PublishAsync(
                new UserRegisteredIntegrationEvent(
                    user.Id,
                    user.IdentityId,
                    user.Email,
                    user.FirstName,
                    user.LastName),
                cancellationToken);
        }

        return MapToResponse(user, currentUser.Roles);
    }

    public async Task<Result<UserResponse>> UpdateCurrentUserProfileAsync(
        UpdateUserProfileRequest request,
        CancellationToken cancellationToken = default)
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
        await cacheService.RemoveAsync(UserByIdCacheKey(user.Id), cancellationToken);

        return MapToResponse(user, currentUser.Roles);
    }

    public async Task<Result<UserResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var cacheKey = UserByIdCacheKey(id);
        var cached = await cacheService.GetAsync<UserResponse>(cacheKey, cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var user = await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        if (user is null)
        {
            return UserErrors.NotFound(id);
        }

        var response = MapToResponse(user, []);
        await cacheService.SetAsync(cacheKey, response, TimeSpan.FromMinutes(5), cancellationToken);
        return response;
    }

    private static UserResponse MapToResponse(User user, IReadOnlyCollection<string> roles) => new(
        user.Id,
        user.IdentityId,
        user.Email,
        user.FirstName,
        user.LastName,
        user.IsActive,
        roles,
        user.CreatedAtUtc,
        user.UpdatedAtUtc);
}
