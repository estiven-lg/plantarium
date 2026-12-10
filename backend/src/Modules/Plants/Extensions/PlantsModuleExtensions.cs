using Microsoft.Extensions.DependencyInjection;

using Plantarium.Modules.Plants.Application.Services;
using Plantarium.Modules.Plants.Domain.Interfaces;
using Plantarium.Modules.Plants.Infrastructure.Persistence.Repositories;

namespace Plantarium.Modules.Plants.Extensions;

public static class PlantsModuleExtensions
{
    public static IServiceCollection AddPlantsModule(
        this IServiceCollection services)
    {
        services.AddScoped<IPlantRepository, PlantRepository>();
        services.AddScoped<IPlantService, PlantService>();

        return services;
    }
}