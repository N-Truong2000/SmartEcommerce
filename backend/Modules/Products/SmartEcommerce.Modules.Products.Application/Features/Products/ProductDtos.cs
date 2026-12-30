namespace SmartEcommerce.Modules.Products.Application.Features.Products;

public sealed record ProductResponse(Guid Id,
                                     string Name,
                                     string Sku,
                                     string? Description,
                                     decimal Price,
                                     int StockQuantity,
                                     bool IsActive,
                                     DateTimeOffset CreatedAtUtc,
                                     DateTimeOffset? UpdatedAtUtc);

public sealed record CreateProductRequest(string Name,
                                          string Sku,
                                          string? Description,
                                          decimal Price,
                                          int StockQuantity);

public sealed record UpdateProductRequest(string Name,
                                          string? Description,
                                          decimal Price,
                                          int StockQuantity,
                                          bool IsActive);
