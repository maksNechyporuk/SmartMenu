using Microsoft.Extensions.DependencyInjection;
using SmartMenu.Ordering.Persistence;
using SmartMenu.Shared.Persistence;

namespace SmartMenu.Ordering;

public static class OrderingModule
{
    public static IServiceCollection AddOrderingModule(this IServiceCollection services, MongoDbSettings settings)
    {
        services.AddSingleton(settings);
        services.AddScoped<OrderingDbContext>();
        return services;
    }
}
