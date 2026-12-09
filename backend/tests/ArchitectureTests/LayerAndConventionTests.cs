using System.Reflection;

using Microsoft.EntityFrameworkCore;

using NetArchTest.Rules;

using Plantarium.Modules.Fruits.Domain.Entities;
using Plantarium.Modules.Plants.Domain.Entities;
using Plantarium.Modules.Seeds.Domain.Entities;

namespace ArchitectureTests;

public class LayerAndConventionTests
{
    private static readonly Assembly ApiAssembly = typeof(FruitsController).Assembly;

    [Fact]
    public void Controllers_ShouldNotDependOnInfrastructureOrEfCore()
    {
        var result = Types
            .InAssembly(ApiAssembly)
            .That()
            .HaveNameEndingWith("Controller")
            .ShouldNot()
            .HaveDependencyOnAny(
                "Microsoft.EntityFrameworkCore",
                "Plantarium.Modules.Fruits.Infrastructure",
                "Plantarium.Modules.Plants.Infrastructure",
                "Plantarium.Modules.Seeds.Infrastructure"
            )
            .GetResult();

        Assert.True(result.IsSuccessful, FormatError(result));
    }

    [Theory]
    [InlineData(typeof(Fruit), "Plantarium.Modules.Fruits")]
    [InlineData(typeof(Plant), "Plantarium.Modules.Plants")]
    [InlineData(typeof(Seed), "Plantarium.Modules.Seeds")]
    public void Interfaces_InDomainAndApplication_ShouldStartWithI(
        Type moduleReferenceType,
        string moduleNamespace
    )
    {
        var result = Types
            .InAssembly(moduleReferenceType.Assembly)
            .That()
            .ResideInNamespace($"{moduleNamespace}.Domain.Interfaces")
            .Or()
            .ResideInNamespace($"{moduleNamespace}.Application.Interfaces")
            .And()
            .AreInterfaces()
            .Should()
            .HaveNameStartingWith("I")
            .GetResult();

        Assert.True(result.IsSuccessful, FormatError(result));
    }

    [Theory]
    [InlineData(typeof(Fruit), "Plantarium.Modules.Fruits.Infrastructure.Persistence.Repositories")]
    [InlineData(typeof(Plant), "Plantarium.Modules.Plants.Infrastructure.Persistence.Repositories")]
    [InlineData(typeof(Seed), "Plantarium.Modules.Seeds.Infrastructure.Persistence.Repositories")]
    public void Repositories_ShouldResideInInfrastructurePersistenceRepositories(
        Type moduleReferenceType,
        string expectedNamespace
    )
    {
        var result = Types
            .InAssembly(moduleReferenceType.Assembly)
            .That()
            .HaveNameEndingWith("Repository")
            .And()
            .AreClasses()
            .Should()
            .ResideInNamespace(expectedNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful, FormatError(result));
    }

    [Theory]
    [InlineData(typeof(Fruit), "Plantarium.Modules.Fruits.Infrastructure.Persistence")]
    [InlineData(typeof(Plant), "Plantarium.Modules.Plants.Infrastructure.Persistence")]
    [InlineData(typeof(Seed), "Plantarium.Modules.Seeds.Infrastructure.Persistence")]
    public void DbContexts_ShouldResideInInfrastructurePersistence(
        Type moduleReferenceType,
        string expectedNamespace
    )
    {
        var result = Types
            .InAssembly(moduleReferenceType.Assembly)
            .That()
            .Inherit(typeof(DbContext))
            .Should()
            .ResideInNamespace(expectedNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful, FormatError(result));
    }

    private static string FormatError(TestResult result)
    {
        if (result.IsSuccessful || result.FailingTypeNames is null)
            return string.Empty;

        return $"Regla arquitectónica incumplida en: {string.Join(", ", result.FailingTypeNames)}";
    }
}