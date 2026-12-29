using System.Reflection;
using NetArchTest.Rules;
using SmartEcommerce.Modules.Products.Application.Features.Products;
using SmartEcommerce.Modules.Products.Contracts;
using SmartEcommerce.Modules.Products.Domain.Products;
using SmartEcommerce.Modules.Products.Infrastructure;
using Xunit;

namespace SmartEcommerce.ArchitectureTests.Layers;

public sealed class ProductsLayerTests
{
    private static readonly Assembly DomainAssembly = typeof(Product).Assembly;
    private static readonly Assembly ApplicationAssembly = typeof(IProductService).Assembly;
    private static readonly Assembly PresentationAssembly = SmartEcommerce.Modules.Products.Presentation.AssemblyReference.Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(ProductsModule).Assembly;
    private static readonly Assembly ContractsAssembly = typeof(IProductsModuleApi).Assembly;

    private const string DomainNamespace = "SmartEcommerce.Modules.Products.Domain";
    private const string ApplicationNamespace = "SmartEcommerce.Modules.Products.Application";
    private const string PresentationNamespace = "SmartEcommerce.Modules.Products.Presentation";
    private const string InfrastructureNamespace = "SmartEcommerce.Modules.Products.Infrastructure";

    [Fact]
    public void ProductsDomain_ShouldNotHaveDependencyOnOuterLayers()
    {
        var result = Types.InAssembly(DomainAssembly)
            .Should()
            .NotHaveDependencyOnAny(
                ApplicationNamespace,
                PresentationNamespace,
                InfrastructureNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful, $"Violating types: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void ProductsApplication_ShouldNotHaveDependencyOnPresentationOrInfrastructure()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .Should()
            .NotHaveDependencyOnAny(
                PresentationNamespace,
                InfrastructureNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful, $"Violating types: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void ProductsPresentation_ShouldNotHaveDependencyOnInfrastructure()
    {
        var result = Types.InAssembly(PresentationAssembly)
            .Should()
            .NotHaveDependencyOn(InfrastructureNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful, $"Violating types: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void ProductsContracts_ShouldNotHaveDependencyOnImplementationLayers()
    {
        var result = Types.InAssembly(ContractsAssembly)
            .Should()
            .NotHaveDependencyOnAny(
                DomainNamespace,
                ApplicationNamespace,
                PresentationNamespace,
                InfrastructureNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful, $"Violating types: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void ProductsInfrastructure_AssemblyShouldBeLoaded()
    {
        Assert.NotNull(InfrastructureAssembly);
    }
}
