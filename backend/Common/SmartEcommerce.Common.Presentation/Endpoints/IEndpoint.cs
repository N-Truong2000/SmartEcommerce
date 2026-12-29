using Microsoft.AspNetCore.Routing;

namespace SmartEcommerce.Common.Presentation.Endpoints;

public interface IEndpoint
{
    void MapEndpoint(IEndpointRouteBuilder app);
}
