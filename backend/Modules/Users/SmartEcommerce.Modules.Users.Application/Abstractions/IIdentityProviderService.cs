namespace SmartEcommerce.Modules.Users.Application.Abstractions;

public sealed record IdentityRegistrationModel(string Email,
                                               string Password,
                                               string FirstName,
                                               string LastName);

public interface IIdentityProviderService
{
    Task<Result<string>> RegisterUserAsync(IdentityRegistrationModel user,
                                           CancellationToken cancellationToken = default);
}
