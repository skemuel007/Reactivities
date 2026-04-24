using Application.Activities;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Activities;

namespace Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistenceServices(this IServiceCollection services)
    {
        services.AddScoped<IActivityRepository, ActivityRepository>();

        return services;
    }
}
