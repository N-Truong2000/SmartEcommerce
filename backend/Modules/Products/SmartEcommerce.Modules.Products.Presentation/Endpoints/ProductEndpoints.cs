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

<<<<<<< HEAD
    private static async Task<Results<Ok<IReadOnlyList<ProductResponse>>, ProblemHttpResult>> GetAll(
        ISender sender,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetProductsQuery(), cancellationToken);
        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : ApiResults.Problem(result);
    }

    private static async Task<Results<Ok<ProductResponse>, ProblemHttpResult>> GetById(
        Guid id,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetProductByIdQuery(id), cancellationToken);
=======
    private static async Task<Results<Ok<IReadOnlyList<ProductResponse>>, ProblemHttpResult>> GetAll(IMessageBus bus,
                                                                                                      CancellationToken cancellationToken)
    {
        var result = await bus.InvokeAsync<Result<IReadOnlyList<ProductResponse>>>(
            new GetProductsQuery(),
            cancellationToken);
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)
        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : ApiResults.Problem(result);
    }

<<<<<<< HEAD
    private static async Task<Results<Created<ProductResponse>, ProblemHttpResult>> Create(
        CreateProductRequest request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
=======
    private static async Task<Results<Ok<ProductResponse>, ProblemHttpResult>> GetById(Guid id,
                                                                                       IMessageBus bus,
                                                                                       CancellationToken cancellationToken)
    {
        var result = await bus.InvokeAsync<Result<ProductResponse>>(
            new GetProductByIdQuery(id),
            cancellationToken);
        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : ApiResults.Problem(result);
    }

    private static async Task<Results<Created<ProductResponse>, ProblemHttpResult>> Create(CreateProductRequest request,
                                                                                           IMessageBus bus,
                                                                                           CancellationToken cancellationToken)
    {
        var result = await bus.InvokeAsync<Result<ProductResponse>>(
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)
            new CreateProductCommand(
                request.Name,
                request.Sku,
                request.Description,
                request.Price,
                request.StockQuantity),
            cancellationToken);
        return result.IsSuccess
            ? TypedResults.Created($"/api/v1/products/{result.Value.Id}", result.Value)
            : ApiResults.Problem(result);
    }

<<<<<<< HEAD
    private static async Task<Results<Ok<ProductResponse>, ProblemHttpResult>> Update(
        Guid id,
        UpdateProductRequest request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
=======
    private static async Task<Results<Ok<ProductResponse>, ProblemHttpResult>> Update(Guid id,
                                                                                      UpdateProductRequest request,
                                                                                      IMessageBus bus,
                                                                                      CancellationToken cancellationToken)
    {
        var result = await bus.InvokeAsync<Result<ProductResponse>>(
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)
            new UpdateProductCommand(
                id,
                request.Name,
                request.Description,
                request.Price,
                request.StockQuantity,
                request.IsActive),
            cancellationToken);
        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : ApiResults.Problem(result);
    }

<<<<<<< HEAD
    private static async Task<Results<NoContent, ProblemHttpResult>> Delete(
        Guid id,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteProductCommand(id), cancellationToken);
=======
    private static async Task<Results<NoContent, ProblemHttpResult>> Delete(Guid id,
                                                                            IMessageBus bus,
                                                                            CancellationToken cancellationToken)
    {
        var result = await bus.InvokeAsync<Result>(
            new DeleteProductCommand(id),
            cancellationToken);
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)
        return result.IsSuccess
            ? TypedResults.NoContent()
            : ApiResults.Problem(result);
    }
}
