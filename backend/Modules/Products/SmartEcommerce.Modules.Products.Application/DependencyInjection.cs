using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SmartEcommerce.Modules.Products.Application.Features.Products;

namespace SmartEcommerce.Modules.Products.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddProductsApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly, includeInternalTypes: true);
        services.AddScoped<IProductService, ProductService>();

        return services;
    }
}
