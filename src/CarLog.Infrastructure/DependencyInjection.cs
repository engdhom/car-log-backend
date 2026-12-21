using CarLog.Application.Abstractions.Email;
using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Abstractions.Security;
using CarLog.Infrastructure.Email;
using CarLog.Infrastructure.Persistence;
using CarLog.Infrastructure.Persistence.Interceptors;
using CarLog.Infrastructure.Security;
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
        // SQL Server DbContext with the audit interceptor
        services.AddScoped<AuditInterceptor>();
        services.AddDbContext<AppDbContext>((serviceProvider, options) => options
            .UseSqlServer(configuration.GetConnectionString("Default"))
            .AddInterceptors(serviceProvider.GetRequiredService<AuditInterceptor>()));

        // Unit of work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Clock, injected so tests can control the time
        services.AddSingleton(TimeProvider.System);

        // Security settings, checked once at startup
        services.AddOptions<SecurityOptions>()
            .Bind(configuration.GetSection(SecurityOptions.SectionName))
            .Validate(settings => settings.SecretHashKey.Length >= 32, "Security:SecretHashKey must be at least 32 characters")
            .ValidateOnStart();
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(settings => settings.SigningKey.Length >= 32, "Jwt:SigningKey must be at least 32 characters")
            .Validate(settings => settings.Issuer.Length > 0 && settings.Audience.Length > 0, "Jwt:Issuer and Jwt:Audience are required")
            .ValidateOnStart();

        // Security services
        services.AddSingleton<IPasswordHasher, IdentityPasswordHasher>();
        services.AddSingleton<ISecretGenerator, SecretGenerator>();
        services.AddSingleton<ISecretHasher, HmacSecretHasher>();
        services.AddSingleton<IAccessTokenIssuer, JwtAccessTokenIssuer>();

        // Email over SMTP
        services.AddOptions<SmtpOptions>()
            .Bind(configuration.GetSection(SmtpOptions.SectionName))
            .Validate(settings => settings.Host.Length > 0 && settings.Port > 0 && settings.FromAddress.Length > 0,
                "Smtp:Host, Smtp:Port and Smtp:FromAddress are required")
            .ValidateOnStart();
        services.AddSingleton<IEmailSender, SmtpEmailSender>();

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
