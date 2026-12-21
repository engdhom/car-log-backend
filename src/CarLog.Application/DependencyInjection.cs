using CarLog.Application.Abstractions;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace CarLog.Application;

/// <summary>
/// Registers Application layer services.
/// </summary>
public static class DependencyInjection
{
    /// <summary>Adds all use cases and validators from this assembly.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        // Find every concrete use case
        var useCaseTypes = assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false } && typeof(IUseCase).IsAssignableFrom(type));

        foreach (var implementation in useCaseTypes)
        {
            // Pick the feature interface (e.g. ILoginUseCase), skip the marker and generic ones
            var contract = implementation.GetInterfaces()
                .Single(contractInterface => typeof(IUseCase).IsAssignableFrom(contractInterface)
                    && contractInterface != typeof(IUseCase)
                    && !contractInterface.IsGenericType);

            services.AddScoped(contract, implementation);
        }

        // Register all FluentValidation validators
        services.AddValidatorsFromAssembly(assembly, includeInternalTypes: true);

        return services;
    }
}
