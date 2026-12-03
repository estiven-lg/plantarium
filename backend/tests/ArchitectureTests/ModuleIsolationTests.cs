using System.Reflection;

using NetArchTest.Rules;

using Plantarium.Modules.Fruits.Domain.Entities;
using Plantarium.Modules.Plants.Domain.Entities;
using Plantarium.Modules.Seeds.Domain.Entities;
using Plantarium.Modules.Shared.Application.Interfaces;

using Xunit;

namespace ArchitectureTests;

public class ModuleIsolationTests
{
    // Obtenemos los ensamblados de cada módulo a partir de una clase conocida de cada uno
    private static readonly Assembly FruitsAssembly = typeof(Fruit).Assembly;
    private static readonly Assembly PlantsAssembly = typeof(Plant).Assembly;
    private static readonly Assembly SeedsAssembly = typeof(Seed).Assembly;
    private static readonly Assembly SharedAssembly = typeof(IImageService).Assembly;

    private const string FruitsNamespace = "Plantarium.Modules.Fruits";
    private const string PlantsNamespace = "Plantarium.Modules.Plants";
    private const string SeedsNamespace = "Plantarium.Modules.Seeds";
    private const string ApiNamespace = "Plantarium.Api";

    [Fact]
    public void fruitsModule_Not_have_Dependencies()
    {
        var result = Types
            .InAssembly(FruitsAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(PlantsNamespace, SeedsNamespace, ApiNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful, ErrorMessage(result));
    }

    [Fact]
    public void plantsModule_Not_have_Dependencies()
    {
        var result = Types
            .InAssembly(PlantsAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(FruitsNamespace, SeedsNamespace, ApiNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful, ErrorMessage(result));
    }

    [Fact]
    public void seedsModule_Not_have_Dependencies()
    {
        var result = Types
            .InAssembly(SeedsAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(FruitsNamespace, PlantsNamespace, ApiNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful, ErrorMessage(result));
    }

    [Fact]
    public void sharedModule_Not_have_Dependencies_On_Business_Modules_Or_Api()
    {
        var result = Types
            .InAssembly(SharedAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(FruitsNamespace, PlantsNamespace, SeedsNamespace, ApiNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful, ErrorMessage(result));
    }

    private static string ErrorMessage(TestResult result)
    {
        if (result.IsSuccessful || result.FailingTypeNames is null)
            return string.Empty;

        return $"Dependencias prohibidas detectadas en: {string.Join(", ", result.FailingTypeNames)}";
    }
}