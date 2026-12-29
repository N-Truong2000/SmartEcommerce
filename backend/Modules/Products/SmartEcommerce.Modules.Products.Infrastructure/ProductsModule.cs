using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SmartEcommerce.Common.Presentation.Endpoints;
using SmartEcommerce.Modules.Products.Application;
using SmartEcommerce.Modules.Products.Application.Abstractions;
using SmartEcommerce.Modules.Products.Contracts;
using SmartEcommerce.Modules.Products.Infrastructure.Persistence;
using SmartEcommerce.Modules.Products.Infrastructure.PublicApi;

namespace SmartEcommerce.Modules.Products.Infrastructure;

public static class ProductsModule
{
    public static IServiceCollection AddProductsModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddProductsApplication();
        services.AddEndpoints(Presentation.AssemblyReference.Assembly);

        var postgresConnection = configuration.GetConnectionString("smartecommercedb")
            ?? configuration.GetConnectionString("DefaultConnection");

        if (!string.IsNullOrWhiteSpace(postgresConnection))
        {
            services.AddDbContext<ProductsDbContext>(options =>
                options.UseNpgsql(postgresConnection, npgsql =>
                    npgsql.MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Products)));
        }

        services.AddScoped<IProductsDbContext>(sp =>
            sp.GetRequiredService<ProductsDbContext>());

        services.AddScoped<IProductsModuleApi, ProductsModuleApi>();

        return services;
    }
}
