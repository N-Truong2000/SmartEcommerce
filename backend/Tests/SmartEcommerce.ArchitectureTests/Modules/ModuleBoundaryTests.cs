using System.Reflection;
using NetArchTest.Rules;
using SmartEcommerce.Modules.Auth.Application.Features.Authentication;
using SmartEcommerce.Modules.Auth.Domain;
using SmartEcommerce.Modules.Auth.Infrastructure;
using SmartEcommerce.Modules.Products.Application.Features.Products;
using SmartEcommerce.Modules.Products.Domain.Products;
using SmartEcommerce.Modules.Products.Infrastructure;
using SmartEcommerce.Modules.Users.Application.Features.Users;
using SmartEcommerce.Modules.Users.Domain.Users;
using SmartEcommerce.Modules.Users.Infrastructure;
using Xunit;

namespace SmartEcommerce.ArchitectureTests.Modules;

public sealed class ModuleBoundaryTests
{
    private static readonly Assembly[] AuthAssemblies =
    [
        typeof(AuthErrors).Assembly,
        typeof(IAuthService).Assembly,
        SmartEcommerce.Modules.Auth.Presentation.AssemblyReference.Assembly,
        typeof(AuthModule).Assembly
    ];

    private static readonly Assembly[] ProductsAssemblies =
    [
        typeof(Product).Assembly,
        typeof(IProductService).Assembly,
        SmartEcommerce.Modules.Products.Presentation.AssemblyReference.Assembly,
        typeof(ProductsModule).Assembly
    ];

    private static readonly Assembly[] UsersAssemblies =
    [
        typeof(User).Assembly,
        typeof(IUserService).Assembly,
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
