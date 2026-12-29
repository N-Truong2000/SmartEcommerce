using SmartEcommerce.Modules.Users.Domain.Users;
using Xunit;

namespace SmartEcommerce.UnitTests.Users;

public sealed class UserDomainTests
{
    [Fact]
    public void Create_ShouldNormalizeEmailAndRaiseDomainEvent()
    {
        var result = User.Create("kc-123", "  Alice@Example.COM ", " Alice ", " Tran ", DateTimeOffset.UtcNow);

        Assert.True(result.IsSuccess);
        Assert.Equal("kc-123", result.Value.IdentityId);
        Assert.Equal("alice@example.com", result.Value.Email);
        Assert.Equal("Alice", result.Value.FirstName);
        Assert.Equal("Tran", result.Value.LastName);
        Assert.Single(result.Value.DomainEvents);
        Assert.IsType<UserRegisteredDomainEvent>(result.Value.DomainEvents.First());
    }

    [Fact]
    public void Create_ShouldFail_WhenIdentityIdMissing()
    {
        var result = User.Create(" ", "alice@example.com", "Alice", "Tran", DateTimeOffset.UtcNow);

        Assert.True(result.IsFailure);
        Assert.Equal(UserErrors.InvalidIdentityId, result.Error);
    }
}
