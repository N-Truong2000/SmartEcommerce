namespace SmartEcommerce.Api.OpenApi;

internal sealed class SecuritySchemesDocumentTransformer : IOpenApiDocumentTransformer
{
<<<<<<< HEAD
    public Task TransformAsync(
        OpenApiDocument document,
        OpenApiDocumentTransformerContext context,
        CancellationToken cancellationToken)
    {
        //document.Components ??= new OpenApiComponents();
        //document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        //document.Components.SecuritySchemes[JwtBearerDefaults.AuthenticationScheme] = new OpenApiSecurityScheme
        //{
        //    Type = SecuritySchemeType.Http,
        //    Scheme = "bearer",
        //    In = ParameterLocation.Header,
        //    BearerFormat = "JWT",
        //    Description = "Nhập accessToken (không cần gõ chữ 'Bearer ')"
        //};

        //document.Components.SecuritySchemes["Api-key"] = new OpenApiSecurityScheme
        //{
        //    Type = SecuritySchemeType.ApiKey,
        //    Name = "X-Api-Key",
        //    In = ParameterLocation.Header,
        //    Description = "Nhập API Key"
        //};

        //document.Security ??= [];
        //document.Security.Add(new OpenApiSecurityRequirement
        //{
        //    [new OpenApiSecuritySchemeReference(JwtBearerDefaults.AuthenticationScheme, document)] = []
        //});
        //document.Security.Add(new OpenApiSecurityRequirement
        //{
        //    [new OpenApiSecuritySchemeReference("Api-key", document)] = []
        //});
=======
    public Task TransformAsync(OpenApiDocument document,
                               OpenApiDocumentTransformerContext context,
                               CancellationToken cancellationToken)
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes[JwtBearerDefaults.AuthenticationScheme] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            In = ParameterLocation.Header,
            BearerFormat = "JWT",
            Description = "Nhập accessToken (không cần gõ chữ 'Bearer ')"
        };

        document.Components.SecuritySchemes["Api-key"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.ApiKey,
            Name = "X-Api-Key",
            In = ParameterLocation.Header,
            Description = "Nhập API Key"
        };

        document.Security ??= [];
        document.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(JwtBearerDefaults.AuthenticationScheme, document)] = []
        });
        document.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Api-key", document)] = []
        });
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)

        return Task.CompletedTask;
    }
}
