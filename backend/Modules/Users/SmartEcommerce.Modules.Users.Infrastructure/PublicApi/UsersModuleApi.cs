using Microsoft.EntityFrameworkCore;
using SmartEcommerce.Modules.Users.Application.Abstractions;
using SmartEcommerce.Modules.Users.Contracts;

namespace SmartEcommerce.Modules.Users.Infrastructure.PublicApi;

internal sealed class UsersModuleApi(IUsersDbContext dbContext) : IUsersModuleApi
{
    public async Task<UserContract?> GetUserByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Users
            .AsNoTracking()
            .Where(u => u.Id == id)
            .Select(u => new UserContract(
                u.Id,
                u.IdentityId,
                u.Email,
                u.FirstName,
                u.LastName,
                u.IsActive))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<UserContract?> GetUserByIdentityIdAsync(
        string identityId,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Users
            .AsNoTracking()
            .Where(u => u.IdentityId == identityId)
            .Select(u => new UserContract(
                u.Id,
                u.IdentityId,
                u.Email,
                u.FirstName,
                u.LastName,
                u.IsActive))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<UserContract?> GetUserByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        return await dbContext.Users
            .AsNoTracking()
            .Where(u => u.Email == normalizedEmail)
            .Select(u => new UserContract(
                u.Id,
                u.IdentityId,
                u.Email,
                u.FirstName,
                u.LastName,
                u.IsActive))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
