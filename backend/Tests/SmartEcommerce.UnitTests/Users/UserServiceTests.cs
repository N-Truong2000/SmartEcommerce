using Microsoft.EntityFrameworkCore;
using NSubstitute;
using SmartEcommerce.Common.Application.Auth;
using SmartEcommerce.Common.Application.Caching;
using SmartEcommerce.Common.Application.Clock;
using SmartEcommerce.Common.Application.EventBus;
using SmartEcommerce.Common.Domain.Results;
using SmartEcommerce.Modules.Users.Application.Abstractions;
using SmartEcommerce.Modules.Users.Application.Features.Users;
using SmartEcommerce.Modules.Users.Contracts.Events;
using SmartEcommerce.Modules.Users.Infrastructure.Persistence;
using Xunit;

namespace SmartEcommerce.UnitTests.Users;

public sealed class UserServiceTests
{
    private static UsersDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<UsersDbContext>()
            .UseInMemoryDatabase($"users-unit-{Guid.NewGuid()}")
            .Options;

        return new UsersDbContext(options);
    }

    [Fact]
    public async Task RegisterAsync_ShouldProvisionInKeycloakAndPersistLocally()
    {
        await using var dbContext = CreateDbContext();
        var identityProvider = Substitute.For<IIdentityProviderService>();
        identityProvider
            .RegisterUserAsync(Arg.Any<IdentityRegistrationModel>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success("kc-user-001"));

        var currentUser = Substitute.For<ICurrentUser>();
        var cacheService = Substitute.For<ICacheService>();
        var eventBus = Substitute.For<IEventBus>();
        var clock = Substitute.For<IDateTimeProvider>();
        clock.UtcNow.Returns(DateTimeOffset.UtcNow);

        var service = new UserService(dbContext, identityProvider, currentUser, cacheService, eventBus, clock);
        var request = new RegisterUserRequest("buyer@example.com", "StrongPass123!", "Minh", "Nguyen");

        var result = await service.RegisterAsync(request);

        Assert.True(result.IsSuccess);
        Assert.Equal("kc-user-001", result.Value.IdentityId);
        Assert.Equal("buyer@example.com", result.Value.Email);
        Assert.Equal(1, await dbContext.Users.CountAsync());
        await eventBus.Received(1).PublishAsync(
            Arg.Is<UserRegisteredIntegrationEvent>(e => e.IdentityId == "kc-user-001"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetCurrentUserAsync_ShouldAutoSyncUserFromKeycloakClaims()
    {
        await using var dbContext = CreateDbContext();
        var identityProvider = Substitute.For<IIdentityProviderService>();
        var currentUser = Substitute.For<ICurrentUser>();
        currentUser.IsAuthenticated.Returns(true);
        currentUser.IdentityId.Returns("kc-sso-999");
        currentUser.Email.Returns("sso@example.com");
        currentUser.FirstName.Returns("Lan");
        currentUser.LastName.Returns("Le");
        currentUser.Roles.Returns(["customer", "admin"]);

        var cacheService = Substitute.For<ICacheService>();
        var eventBus = Substitute.For<IEventBus>();
        var clock = Substitute.For<IDateTimeProvider>();
        clock.UtcNow.Returns(DateTimeOffset.UtcNow);

        var service = new UserService(dbContext, identityProvider, currentUser, cacheService, eventBus, clock);

        var result = await service.GetCurrentUserAsync();

        Assert.True(result.IsSuccess);
        Assert.Equal("kc-sso-999", result.Value.IdentityId);
        Assert.Equal("sso@example.com", result.Value.Email);
        Assert.Contains("admin", result.Value.Roles);
        Assert.Equal(1, await dbContext.Users.CountAsync());
    }
}
