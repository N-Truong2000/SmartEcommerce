using Microsoft.EntityFrameworkCore;
using SmartEcommerce.Domain.Entities;

namespace SmartEcommerce.Application.Abstractions.Persistence;

public interface IApplicationDbContext
{
    DbSet<Product> Products { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
