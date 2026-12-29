using Microsoft.EntityFrameworkCore;
using SmartEcommerce.Modules.Users.Domain.Users;

namespace SmartEcommerce.Modules.Users.Application.Abstractions;

public interface IUsersDbContext
{
    DbSet<User> Users { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
