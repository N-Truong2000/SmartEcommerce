using System.Reflection;
using NetArchTest.Rules;
using SmartEcommerce.Common.Application.Caching;
using SmartEcommerce.Common.Domain.Entities;
using SmartEcommerce.Common.Infrastructure.Auth;
using SmartEcommerce.Common.Presentation.Endpoints;
using Xunit;

namespace SmartEcommerce.ArchitectureTests.Layers;

public sealed class CommonLayerTests
{
    private static readonly Assembly CommonDomainAssembly = typeof(BaseEntity).Assembly;
    private static readonly Assembly CommonApplicationAssembly = typeof(ICacheService).Assembly;
    private static readonly Assembly CommonInfrastructureAssembly = typeof(KeycloakOptions).Assembly;
    private static readonly Assembly CommonPresentationAssembly = typeof(IEndpoint).Assembly;

    private const string CommonApplicationNamespace = "SmartEcommerce.Common.Application";
    private const string CommonInfrastructureNamespace = "SmartEcommerce.Common.Infrastructure";
    private const string CommonPresentationNamespace = "SmartEcommerce.Common.Presentation";
    private const string ModulesNamespace = "SmartEcommerce.Modules";

    [Fact]
    public void CommonDomain_ShouldNotHaveDependencyOnOuterLayersOrModules()
    {
        var result = Types.InAssembly(CommonDomainAssembly)
            .Should()
            .NotHaveDependencyOnAny(
                CommonApplicationNamespace,
                CommonInfrastructureNamespace,
                CommonPresentationNamespace,
                ModulesNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful, $"Violating types: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void CommonApplication_ShouldNotHaveDependencyOnInfrastructurePresentationOrModules()
    {
        var result = Types.InAssembly(CommonApplicationAssembly)
            .Should()
            .NotHaveDependencyOnAny(
                CommonInfrastructureNamespace,
                CommonPresentationNamespace,
                ModulesNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful, $"Violating types: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void CommonPresentation_ShouldNotHaveDependencyOnInfrastructureOrModules()
    {
        var result = Types.InAssembly(CommonPresentationAssembly)
            .Should()
            .NotHaveDependencyOnAny(
                CommonInfrastructureNamespace,
                ModulesNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful, $"Violating types: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void CommonInfrastructure_ShouldNotHaveDependencyOnModules()
    {
        var result = Types.InAssembly(CommonInfrastructureAssembly)
            .Should()
            .NotHaveDependencyOn(ModulesNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful, $"Violating types: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }
}
