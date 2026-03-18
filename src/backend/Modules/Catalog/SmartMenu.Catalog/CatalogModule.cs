using Microsoft.Extensions.DependencyInjection;
using SmartMenu.Catalog.Persistence;
using SmartMenu.Shared.Persistence;

namespace SmartMenu.Catalog;

public static class CatalogModule
{
    public static IServiceCollection AddCatalogModule(this IServiceCollection services, MongoDbSettings settings)
    {
        services.AddSingleton(settings);
        services.AddScoped<CatalogDbContext>();
        return services;
    }
}
