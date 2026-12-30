namespace SmartEcommerce.Modules.Products.Presentation.Endpoints;

internal sealed class ProductEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/products")
            .WithTags("Products")
            .MapToApiVersion(1.0);

        group.MapGet("/", GetAll)
            .WithName("GetProducts")
            .WithSummary("Get all products");

        group.MapGet("/{id:guid}", GetById)
            .WithName("GetProductById")
            .WithSummary("Get product by ID");

        group.MapPost("/", Create)
            .WithName("CreateProduct")
            .WithSummary("Create a new product")
            .WithValidation<CreateProductRequest>();

        group.MapPut("/{id:guid}", Update)
            .WithName("UpdateProduct")
            .WithSummary("Update an existing product")
            .WithValidation<UpdateProductRequest>();

        group.MapDelete("/{id:guid}", Delete)
            .WithName("DeleteProduct")
            .WithSummary("Delete a product");
    }

    private static async Task<Ok<IReadOnlyList<ProductResponse>>> GetAll(
        IProductService productService,
        CancellationToken cancellationToken)
        => TypedResults.Ok(await productService.GetAllAsync(cancellationToken));

    private static async Task<Results<Ok<ProductResponse>, ProblemHttpResult>> GetById(
        Guid id,
        IProductService productService,
        CancellationToken cancellationToken)
    {
        var result = await productService.GetByIdAsync(id, cancellationToken);
        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : ApiResults.Problem(result);
    }

    private static async Task<Results<Created<ProductResponse>, ProblemHttpResult>> Create(
        CreateProductRequest request,
        IProductService productService,
        CancellationToken cancellationToken)
    {
        var result = await productService.CreateAsync(request, cancellationToken);
        return result.IsSuccess
            ? TypedResults.Created($"/api/v1/products/{result.Value.Id}", result.Value)
            : ApiResults.Problem(result);
    }

    private static async Task<Results<Ok<ProductResponse>, ProblemHttpResult>> Update(
        Guid id,
        UpdateProductRequest request,
        IProductService productService,
        CancellationToken cancellationToken)
    {
        var result = await productService.UpdateAsync(id, request, cancellationToken);
        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : ApiResults.Problem(result);
    }

    private static async Task<Results<NoContent, ProblemHttpResult>> Delete(
        Guid id,
        IProductService productService,
        CancellationToken cancellationToken)
    {
        var result = await productService.DeleteAsync(id, cancellationToken);
        return result.IsSuccess
            ? TypedResults.NoContent()
            : ApiResults.Problem(result);
    }
}
