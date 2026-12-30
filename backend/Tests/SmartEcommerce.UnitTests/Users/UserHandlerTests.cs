namespace SmartEcommerce.UnitTests.Users;

public sealed class UserHandlerTests
{
    private static UsersDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<UsersDbContext>()
            .UseInMemoryDatabase($"users-unit-{Guid.NewGuid()}")
            .Options;

        return new UsersDbContext(options);
    }

    [Fact]
<<<<<<< HEAD
    public async Task RegisterUserCommandHandler_ShouldProvisionInKeycloakAndPersistLocally()
=======
    public async Task RegisterUserCommandHandler_ShouldProvisionInKeycloakAndRaiseDomainEvent()
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)
    {
        await using var dbContext = CreateDbContext();
        var identityProvider = Substitute.For<IIdentityProviderService>();
        identityProvider
            .RegisterUserAsync(Arg.Any<IdentityRegistrationModel>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success("kc-user-001"));

<<<<<<< HEAD
        var eventBus = Substitute.For<IEventBus>();
        var clock = Substitute.For<IDateTimeProvider>();
        clock.UtcNow.Returns(DateTimeOffset.UtcNow);

        var handler = new RegisterUserCommandHandler(dbContext, identityProvider, eventBus, clock);
=======
        var clock = Substitute.For<IDateTimeProvider>();
        clock.UtcNow.Returns(DateTimeOffset.UtcNow);

        var handler = new RegisterUserCommandHandler(dbContext, identityProvider, clock);
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)
        var command = new RegisterUserCommand("buyer@example.com", "StrongPass123!", "Minh", "Nguyen");

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("kc-user-001", result.Value.IdentityId);
        Assert.Equal("buyer@example.com", result.Value.Email);
        Assert.Equal(1, await dbContext.Users.CountAsync());

        var persisted = await dbContext.Users.SingleAsync();
        Assert.Single(persisted.DomainEvents);
        var domainEvent = Assert.IsType<UserRegisteredDomainEvent>(persisted.DomainEvents.First());
        Assert.Equal("kc-user-001", domainEvent.IdentityId);
    }

    [Fact]
<<<<<<< HEAD
    public async Task GetCurrentUserQueryHandler_ShouldAutoSyncUserFromKeycloakClaims()
=======
    public async Task GetCurrentUserQueryHandler_ShouldAutoSyncUserFromKeycloakClaimsAndRaiseDomainEvent()
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)
    {
        await using var dbContext = CreateDbContext();
        var currentUser = Substitute.For<ICurrentUser>();
        currentUser.IsAuthenticated.Returns(true);
        currentUser.IdentityId.Returns("kc-sso-999");
        currentUser.Email.Returns("sso@example.com");
        currentUser.FirstName.Returns("Lan");
        currentUser.LastName.Returns("Le");
        currentUser.Roles.Returns(["customer", "admin"]);

<<<<<<< HEAD
        var eventBus = Substitute.For<IEventBus>();
        var clock = Substitute.For<IDateTimeProvider>();
        clock.UtcNow.Returns(DateTimeOffset.UtcNow);

        var handler = new GetCurrentUserQueryHandler(dbContext, currentUser, eventBus, clock);
=======
        var clock = Substitute.For<IDateTimeProvider>();
        clock.UtcNow.Returns(DateTimeOffset.UtcNow);

        var handler = new GetCurrentUserQueryHandler(dbContext, currentUser, clock);
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)

        var result = await handler.Handle(new GetCurrentUserQuery(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("kc-sso-999", result.Value.IdentityId);
        Assert.Equal("sso@example.com", result.Value.Email);
        Assert.Contains("admin", result.Value.Roles);
        Assert.Equal(1, await dbContext.Users.CountAsync());

        var persisted = await dbContext.Users.SingleAsync();
        Assert.Single(persisted.DomainEvents);
        Assert.IsType<UserRegisteredDomainEvent>(persisted.DomainEvents.First());
    }
}
