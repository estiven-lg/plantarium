using NetArchTest.Rules;

using Plantarium.Modules.Fruits.Domain.Entities;
using Plantarium.Modules.Plants.Domain.Entities;
using Plantarium.Modules.Seeds.Domain.Entities;

using Xunit;

namespace ArchitectureTests;

public class CleanArchitectureTests
{
    [Theory]
    [InlineData(typeof(Fruit), "Plantarium.Modules.Fruits.Domain")]
    [InlineData(typeof(Plant), "Plantarium.Modules.Plants.Domain")]
    [InlineData(typeof(Seed), "Plantarium.Modules.Seeds.Domain")]
    public void Domain_isolated_from_other_modules(
        Type tipoReferenciaModulo,
        string domainNamespace
    )
    {
        var resultado = Types
            .InAssembly(tipoReferenciaModulo.Assembly)
            .That()
            .ResideInNamespace(domainNamespace)
            .ShouldNot()
            .HaveDependencyOnAny(
                "Microsoft.EntityFrameworkCore",
                "System.Net.Http",
                "Plantarium.Modules.Shared.Infrastructure",
                $"{domainNamespace.Replace(".Domain", ".Infrastructure")}",
                $"{domainNamespace.Replace(".Domain", ".Application")}"
            )
            .GetResult();

        Assert.True(
            resultado.IsSuccessful,
            $"Violación de Clean Architecture en {domainNamespace}: {string.Join(", ", resultado.FailingTypeNames ?? [])}"
        );
    }

    [Theory]
    [InlineData(typeof(Fruit), "Plantarium.Modules.Fruits.Application")]
    [InlineData(typeof(Plant), "Plantarium.Modules.Plants.Application")]
    [InlineData(typeof(Seed), "Plantarium.Modules.Seeds.Application")]
    public void Application_should_not_depend_on_infrastructure_or_efcore(
        Type tipoReferenciaModulo,
        string applicationNamespace
    )
    {
        var resultado = Types
            .InAssembly(tipoReferenciaModulo.Assembly)
            .That()
            .ResideInNamespace(applicationNamespace)
            .ShouldNot()
            .HaveDependencyOnAny(
                "Microsoft.EntityFrameworkCore",
                "Microsoft.AspNetCore",
                $"{applicationNamespace.Replace(".Application", ".Infrastructure")}"
            )
            .GetResult();

        Assert.True(
            resultado.IsSuccessful,
            $"Violación de Clean Architecture en {applicationNamespace}: {string.Join(", ", resultado.FailingTypeNames ?? [])}"
        );
    }
}