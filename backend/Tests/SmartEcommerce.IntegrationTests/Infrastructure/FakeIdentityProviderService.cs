using System.Collections.Concurrent;
using SmartEcommerce.Common.Domain.Results;
using SmartEcommerce.Modules.Users.Application.Abstractions;
using SmartEcommerce.Modules.Users.Domain.Users;

namespace SmartEcommerce.IntegrationTests.Infrastructure;

public sealed class FakeIdentityProviderService : IIdentityProviderService
{
    private readonly ConcurrentDictionary<string, string> _registeredByEmail = new(StringComparer.OrdinalIgnoreCase);

    public Task<Result<string>> RegisterUserAsync(
        IdentityRegistrationModel user,
        CancellationToken cancellationToken = default)
    {
        var identityId = $"kc-{Guid.NewGuid():N}";
        if (!_registeredByEmail.TryAdd(user.Email, identityId))
        {
            return Task.FromResult(Result.Failure<string>(UserErrors.EmailAlreadyExists(user.Email)));
        }

        return Task.FromResult(Result.Success(identityId));
    }
}
