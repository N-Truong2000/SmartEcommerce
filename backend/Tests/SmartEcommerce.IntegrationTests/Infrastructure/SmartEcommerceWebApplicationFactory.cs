using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SmartEcommerce.Modules.Auth.Application.Abstractions;
using SmartEcommerce.Modules.Products.Infrastructure.Persistence;
using SmartEcommerce.Modules.Users.Application.Abstractions;
using SmartEcommerce.Modules.Users.Infrastructure.Persistence;

namespace SmartEcommerce.IntegrationTests.Infrastructure;

public sealed class SmartEcommerceWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _productsDbName = $"products-integration-{Guid.NewGuid()}";
    private readonly string _usersDbName = $"users-integration-{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<ProductsDbContext>>();
            services.RemoveAll<ProductsDbContext>();
            services.AddDbContext<ProductsDbContext>(options =>
                options.UseInMemoryDatabase(_productsDbName));

            services.RemoveAll<DbContextOptions<UsersDbContext>>();
            services.RemoveAll<UsersDbContext>();
            services.AddDbContext<UsersDbContext>(options =>
                options.UseInMemoryDatabase(_usersDbName));

            services.RemoveAll<IIdentityProviderService>();
            services.AddSingleton<IIdentityProviderService, FakeIdentityProviderService>();

            services.RemoveAll<IAuthIdentityProvider>();
            services.AddSingleton<IAuthIdentityProvider, FakeAuthIdentityProvider>();

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = TestAuthHandler.SchemeName;
                options.DefaultChallengeScheme = TestAuthHandler.SchemeName;
                options.DefaultScheme = TestAuthHandler.SchemeName;
            })
            .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.SchemeName, _ => { });
        });
    }
}
