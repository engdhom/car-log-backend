using CarLog.Application.Abstractions.Persistence;
using CarLog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CarLog.Infrastructure;

/// <summary>
/// Registers Infrastructure layer services.
/// </summary>
public static class DependencyInjection
{
    /// <summary>Adds the database, unit of work and all repositories.</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // SQL Server DbContext
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("Default")));

        // Unit of work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Find every concrete repository
        var repositoryTypes = typeof(DependencyInjection).Assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false } && typeof(IRepository).IsAssignableFrom(type));

        foreach (var implementation in repositoryTypes)
        {
            // Register against the entity interface (e.g. IVehicleRepository), skip the marker and generic ones
            var contract = implementation.GetInterfaces()
                .Single(contractInterface => typeof(IRepository).IsAssignableFrom(contractInterface)
                    && contractInterface != typeof(IRepository)
                    && !contractInterface.IsGenericType);

            services.AddScoped(contract, implementation);
        }

        return services;
    }
}
