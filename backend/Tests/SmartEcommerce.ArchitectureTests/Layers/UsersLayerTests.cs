using System.Reflection;
using NetArchTest.Rules;
using SmartEcommerce.Modules.Users.Application.Features.Users;
using SmartEcommerce.Modules.Users.Contracts;
using SmartEcommerce.Modules.Users.Domain.Users;
using SmartEcommerce.Modules.Users.Infrastructure;
using Xunit;

namespace SmartEcommerce.ArchitectureTests.Layers;

public sealed class UsersLayerTests
{
    private static readonly Assembly DomainAssembly = typeof(User).Assembly;
    private static readonly Assembly ApplicationAssembly = typeof(IUserService).Assembly;
    private static readonly Assembly PresentationAssembly = SmartEcommerce.Modules.Users.Presentation.AssemblyReference.Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(UsersModule).Assembly;
    private static readonly Assembly ContractsAssembly = typeof(IUsersModuleApi).Assembly;

    private const string DomainNamespace = "SmartEcommerce.Modules.Users.Domain";
    private const string ApplicationNamespace = "SmartEcommerce.Modules.Users.Application";
    private const string PresentationNamespace = "SmartEcommerce.Modules.Users.Presentation";
    private const string InfrastructureNamespace = "SmartEcommerce.Modules.Users.Infrastructure";

    [Fact]
    public void UsersDomain_ShouldNotHaveDependencyOnOuterLayers()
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
    public void UsersApplication_ShouldNotHaveDependencyOnPresentationOrInfrastructure()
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
    public void UsersPresentation_ShouldNotHaveDependencyOnInfrastructure()
    {
        var result = Types.InAssembly(PresentationAssembly)
            .Should()
            .NotHaveDependencyOn(InfrastructureNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful, $"Violating types: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void UsersContracts_ShouldNotHaveDependencyOnImplementationLayers()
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
    public void UsersInfrastructure_AssemblyShouldBeLoaded()
    {
        Assert.NotNull(InfrastructureAssembly);
    }
}
