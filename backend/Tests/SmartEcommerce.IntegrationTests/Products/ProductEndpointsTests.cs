using System.Net;
using System.Net.Http.Json;
using SmartEcommerce.IntegrationTests.Infrastructure;
using SmartEcommerce.Modules.Products.Application.Features.Products;
using Xunit;

namespace SmartEcommerce.IntegrationTests.Products;

public sealed class ProductEndpointsTests : IClassFixture<SmartEcommerceWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ProductEndpointsTests(SmartEcommerceWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task RootEndpoint_ShouldReturnApiMetadata()
    {
        var response = await _client.GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("SmartEcommerce.Api", body);
    }

    [Fact]
    public async Task ProductCrudLifecycle_ShouldWorkEndToEnd()
    {
        var createRequest = new CreateProductRequest("Gaming Monitor", "MON-27-4K", "4K IPS", 499.99m, 20);
        var createResponse = await _client.PostAsJsonAsync("/api/products", createRequest);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<ProductResponse>();
        Assert.NotNull(created);
        Assert.Equal("MON-27-4K", created.Sku);

        var getResponse = await _client.GetAsync($"/api/products/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var updateRequest = new UpdateProductRequest("Gaming Monitor OLED", "4K OLED", 699.99m, 15, true);
        var updateResponse = await _client.PutAsJsonAsync($"/api/products/{created.Id}", updateRequest);
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        var updated = await updateResponse.Content.ReadFromJsonAsync<ProductResponse>();
        Assert.NotNull(updated);
        Assert.Equal("Gaming Monitor OLED", updated.Name);

        var deleteResponse = await _client.DeleteAsync($"/api/products/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var afterDeleteResponse = await _client.GetAsync($"/api/products/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, afterDeleteResponse.StatusCode);
    }

    [Fact]
    public async Task CreateProduct_ShouldReturnBadRequest_WhenValidationFails()
    {
        var invalidRequest = new CreateProductRequest("", "", null, -10m, -1);

        var response = await _client.PostAsJsonAsync("/api/products", invalidRequest);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateProduct_ShouldReturnConflict_WhenSkuIsDuplicated()
    {
        var request = new CreateProductRequest("USB-C Hub", "HUB-DUP-01", null, 39.99m, 10);

        var first = await _client.PostAsJsonAsync("/api/products", request);
        var second = await _client.PostAsJsonAsync("/api/products", request);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }
}
