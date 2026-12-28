using Microsoft.AspNetCore.Http.HttpResults;
using SmartEcommerce.Application.Features.Products;

namespace SmartEcommerce.ApiService.Endpoints;

public static class ProductEndpoints
{
    public static RouteGroupBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products")
            .WithTags("Products");

        group.MapGet("/", GetAll)
            .WithName("GetProducts")
            .WithSummary("Get all products");

        group.MapGet("/{id:guid}", GetById)
            .WithName("GetProductById")
            .WithSummary("Get product by ID");

        group.MapPost("/", Create)
            .WithName("CreateProduct")
            .WithSummary("Create a new product");

        group.MapPut("/{id:guid}", Update)
            .WithName("UpdateProduct")
            .WithSummary("Update an existing product");

        group.MapDelete("/{id:guid}", Delete)
            .WithName("DeleteProduct")
            .WithSummary("Delete a product");

        return group;
    }

    private static async Task<Ok<IReadOnlyList<ProductResponse>>> GetAll(
        IProductService productService,
        CancellationToken cancellationToken)
        => TypedResults.Ok(await productService.GetAllAsync(cancellationToken));

    private static async Task<Results<Ok<ProductResponse>, NotFound>> GetById(
        Guid id,
        IProductService productService,
        CancellationToken cancellationToken)
    {
        var product = await productService.GetByIdAsync(id, cancellationToken);
        return product is not null
            ? TypedResults.Ok(product)
            : TypedResults.NotFound();
    }

    private static async Task<Created<ProductResponse>> Create(
        CreateProductRequest request,
        IProductService productService,
        CancellationToken cancellationToken)
    {
        var product = await productService.CreateAsync(request, cancellationToken);
        return TypedResults.Created($"/api/products/{product.Id}", product);
    }

    private static async Task<Results<Ok<ProductResponse>, NotFound>> Update(
        Guid id,
        UpdateProductRequest request,
        IProductService productService,
        CancellationToken cancellationToken)
    {
        var product = await productService.UpdateAsync(id, request, cancellationToken);
        return product is not null
            ? TypedResults.Ok(product)
            : TypedResults.NotFound();
    }

    private static async Task<Results<NoContent, NotFound>> Delete(
        Guid id,
        IProductService productService,
        CancellationToken cancellationToken)
    {
        var deleted = await productService.DeleteAsync(id, cancellationToken);
        return deleted
            ? TypedResults.NoContent()
            : TypedResults.NotFound();
    }
}
