namespace SmartEcommerce.Modules.Products.Infrastructure;

public static class ProductsModule
{
    public static IServiceCollection AddProductsModule(this IServiceCollection services,
                                                       IConfiguration configuration)
    {
        services.AddProductsApplication();
        services.AddEndpoints(Presentation.AssemblyReference.Assembly);

        var postgresConnection = configuration.GetConnectionString("smartecommercedb")
            ?? configuration.GetConnectionString("DefaultConnection");

        if (!string.IsNullOrWhiteSpace(postgresConnection))
        {
            services.AddDbContextWithWolverineIntegration<ProductsDbContext>(options =>
                options.UseNpgsql(postgresConnection, npgsql =>
                    npgsql.MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Products)));
        }

        services.AddScoped<IProductsDbContext, WolverineProductsDbContext>();
        services.AddScoped<IProductsModuleApi, ProductsModuleApi>();

        return services;
    }
}
