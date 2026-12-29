using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SmartEcommerce.Common.Presentation.Endpoints;
using SmartEcommerce.Modules.Users.Application;
using SmartEcommerce.Modules.Users.Application.Abstractions;
using SmartEcommerce.Modules.Users.Contracts;
using SmartEcommerce.Modules.Users.Infrastructure.Identity;
using SmartEcommerce.Modules.Users.Infrastructure.Persistence;
using SmartEcommerce.Modules.Users.Infrastructure.PublicApi;

namespace SmartEcommerce.Modules.Users.Infrastructure;

public static class UsersModule
{
    public static IServiceCollection AddUsersModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddUsersApplication();
        services.AddEndpoints(Presentation.AssemblyReference.Assembly);

        var postgresConnection = configuration.GetConnectionString("smartecommercedb")
            ?? configuration.GetConnectionString("DefaultConnection");

        if (!string.IsNullOrWhiteSpace(postgresConnection))
        {
            services.AddDbContext<UsersDbContext>(options =>
                options.UseNpgsql(postgresConnection, npgsql =>
                    npgsql.MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Users)));
        }

        services.AddScoped<IUsersDbContext>(sp =>
            sp.GetRequiredService<UsersDbContext>());

        services.AddTransient<KeycloakAuthDelegatingHandler>();
        services.AddHttpClient<KeycloakAdminClient>()
            .AddHttpMessageHandler<KeycloakAuthDelegatingHandler>();

        services.AddTransient<IIdentityProviderService, KeycloakIdentityProviderService>();
        services.AddScoped<IUsersModuleApi, UsersModuleApi>();

        return services;
    }
}
