using Microsoft.Extensions.DependencyInjection;

using Plantarium.Modules.Shared.Application.Interfaces;


namespace Plantarium.Modules.Shared.Extensions;

public static class SharedModuleExtensions
{
    public static IServiceCollection AddSharedModule(this IServiceCollection services)
    {
        services.AddHttpClient<IImageService, ImageValidator>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(5);
        });

        return services;
    }
}