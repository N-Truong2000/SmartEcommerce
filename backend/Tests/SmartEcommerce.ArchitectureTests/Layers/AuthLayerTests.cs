using System.Reflection;
using NetArchTest.Rules;
using SmartEcommerce.Modules.Auth.Application.Features.Authentication;
using SmartEcommerce.Modules.Auth.Contracts;
using SmartEcommerce.Modules.Auth.Domain;
using SmartEcommerce.Modules.Auth.Infrastructure;
using Xunit;

namespace SmartEcommerce.ArchitectureTests.Layers;

public sealed class AuthLayerTests
{
    private static readonly Assembly DomainAssembly = typeof(AuthErrors).Assembly;
    private static readonly Assembly ApplicationAssembly = typeof(IAuthService).Assembly;
    private static readonly Assembly PresentationAssembly = SmartEcommerce.Modules.Auth.Presentation.AssemblyReference.Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(AuthModule).Assembly;
    private static readonly Assembly ContractsAssembly = typeof(IAuthModuleApi).Assembly;

    private const string DomainNamespace = "SmartEcommerce.Modules.Auth.Domain";
    private const string ApplicationNamespace = "SmartEcommerce.Modules.Auth.Application";
    private const string PresentationNamespace = "SmartEcommerce.Modules.Auth.Presentation";
    private const string InfrastructureNamespace = "SmartEcommerce.Modules.Auth.Infrastructure";

    [Fact]
    public void AuthDomain_ShouldNotHaveDependencyOnOuterLayers()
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
    public void AuthApplication_ShouldNotHaveDependencyOnPresentationOrInfrastructure()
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
    public void AuthPresentation_ShouldNotHaveDependencyOnInfrastructure()
    {
        var result = Types.InAssembly(PresentationAssembly)
            .Should()
            .NotHaveDependencyOn(InfrastructureNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful, $"Violating types: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void AuthContracts_ShouldNotHaveDependencyOnImplementationLayers()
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
    public void AuthInfrastructure_AssemblyShouldBeLoaded()
    {
        Assert.NotNull(InfrastructureAssembly);
    }
}
