using Microsoft.Extensions.DependencyInjection;
using Application.Abstractions.Repositories;

namespace Infrastructure;

public static class InfrastructureDependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<InMemoryDbContext>();
        services.AddScoped<IUsersRepository, InMemoryUsersRepository>();
        services.AddScoped<IUserRolesRepository, InMemoryUserRolesRepository>();
        return services;
    }
}
