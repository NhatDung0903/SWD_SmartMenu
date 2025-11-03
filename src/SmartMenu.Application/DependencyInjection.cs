using Microsoft.Extensions.DependencyInjection;

namespace SmartMenu.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Register application-level services and orchestrators here.
        return services;
    }
}
