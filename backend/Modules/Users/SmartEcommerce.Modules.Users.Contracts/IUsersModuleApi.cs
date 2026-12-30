namespace SmartEcommerce.Modules.Users.Contracts;

public sealed record UserContract(Guid Id,
                                  string IdentityId,
                                  string Email,
                                  string FirstName,
                                  string LastName,
                                  bool IsActive);

public interface IUsersModuleApi
{
    Task<UserContract?> GetUserByIdAsync(Guid id,
                                         CancellationToken cancellationToken = default);
    Task<UserContract?> GetUserByIdentityIdAsync(string identityId,
                                                 CancellationToken cancellationToken = default);
    Task<UserContract?> GetUserByEmailAsync(string email,
                                            CancellationToken cancellationToken = default);
}
