namespace SmartEcommerce.ArchitectureTests.Modules;

public sealed class ModuleBoundaryTests
{
    private static readonly Assembly[] AuthAssemblies =
    [
        typeof(AuthErrors).Assembly,
        typeof(LoginCommand).Assembly,
        SmartEcommerce.Modules.Auth.Presentation.AssemblyReference.Assembly,
        typeof(AuthModule).Assembly
    ];

    private static readonly Assembly[] ProductsAssemblies =
    [
        typeof(Product).Assembly,
        typeof(CreateProductCommand).Assembly,
        SmartEcommerce.Modules.Products.Presentation.AssemblyReference.Assembly,
        typeof(ProductsModule).Assembly
    ];

    private static readonly Assembly[] UsersAssemblies =
    [
        typeof(User).Assembly,
        typeof(RegisterUserCommand).Assembly,
        SmartEcommerce.Modules.Users.Presentation.AssemblyReference.Assembly,
        typeof(UsersModule).Assembly
    ];

    [Fact]
    public void ProductsModule_ShouldNotReferenceUsersModuleInternals()
    {
        string[] forbiddenUsersNamespaces =
        [
            "SmartEcommerce.Modules.Users.Domain",
            "SmartEcommerce.Modules.Users.Application",
            "SmartEcommerce.Modules.Users.Presentation",
            "SmartEcommerce.Modules.Users.Infrastructure"
        ];

        var result = Types.InAssemblies(ProductsAssemblies)
            .Should()
            .NotHaveDependencyOnAny(forbiddenUsersNamespaces)
            .GetResult();

        Assert.True(result.IsSuccessful, $"Violating types: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void UsersModule_ShouldNotReferenceProductsModuleInternals()
    {
        string[] forbiddenProductsNamespaces =
        [
            "SmartEcommerce.Modules.Products.Domain",
            "SmartEcommerce.Modules.Products.Application",
            "SmartEcommerce.Modules.Products.Presentation",
            "SmartEcommerce.Modules.Products.Infrastructure"
        ];

        var result = Types.InAssemblies(UsersAssemblies)
            .Should()
            .NotHaveDependencyOnAny(forbiddenProductsNamespaces)
            .GetResult();

        Assert.True(result.IsSuccessful, $"Violating types: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void AuthModule_ShouldNotReferenceUsersOrProductsModuleInternals()
    {
        string[] forbiddenNamespaces =
        [
            "SmartEcommerce.Modules.Users.Domain",
            "SmartEcommerce.Modules.Users.Application",
            "SmartEcommerce.Modules.Users.Presentation",
            "SmartEcommerce.Modules.Users.Infrastructure",
            "SmartEcommerce.Modules.Products.Domain",
            "SmartEcommerce.Modules.Products.Application",
            "SmartEcommerce.Modules.Products.Presentation",
            "SmartEcommerce.Modules.Products.Infrastructure"
        ];

        var result = Types.InAssemblies(AuthAssemblies)
            .Should()
            .NotHaveDependencyOnAny(forbiddenNamespaces)
            .GetResult();

        Assert.True(result.IsSuccessful, $"Violating types: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }
}
