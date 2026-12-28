using Microsoft.Extensions.DependencyInjection;
using SmartEcommerce.Application.Features.Products;

namespace SmartEcommerce.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        return services;
    }
}
