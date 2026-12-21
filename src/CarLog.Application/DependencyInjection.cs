using CarLog.Application.Features.Client.Vehicles.Common.OwnedVehicleFinder;
using CarLog.Application.Features.Client.Vehicles.Common.TransferCodeIssuer;
using CarLog.Application.Features.Client.Vehicles.Common.VehicleFormPreparer;
using CarLog.Application.Features.Client.Vehicles.Common.VehicleReader;
using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.Accounts.Common.OneTimeCodeSender;
using CarLog.Application.Features.Client.Accounts.Common.OneTimeCodeVerifier;
using CarLog.Application.Features.Client.Accounts.Common.ProfileReader;
using CarLog.Application.Features.Client.Accounts.Common.SessionIssuer;
using CarLog.Application.Features.Client.Accounts.Common;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CarLog.Application;

/// <summary>
/// Registers Application layer services.
/// </summary>
public static class DependencyInjection
{
    /// <summary>Adds all use cases, validators and shared feature services from this assembly.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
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

        // Services shared by the account use cases
        services.AddScoped<IOneTimeCodeSender, OneTimeCodeSender>();
        services.AddScoped<IOneTimeCodeVerifier, OneTimeCodeVerifier>();
        services.AddScoped<ISessionIssuer, SessionIssuer>();
        services.AddScoped<IProfileReader, ProfileReader>();

        // Services shared by the vehicle use cases
        services.AddScoped<IVehicleFormPreparer, VehicleFormPreparer>();
        services.AddScoped<ITransferCodeIssuer, TransferCodeIssuer>();
        services.AddScoped<IOwnedVehicleFinder, OwnedVehicleFinder>();
        services.AddScoped<IVehicleReader, VehicleReader>();

        // Account durations; the defaults are the analyst decisions (Q-14)
        services.AddOptions<AccountOptions>()
            .Bind(configuration.GetSection(AccountOptions.SectionName))
            .Validate(options => options.CodeLifetime > TimeSpan.Zero
                && options.CodeResendCooldown > TimeSpan.Zero
                && options.CodeLimitWindow > TimeSpan.Zero
                && options.RefreshTokenLifetime > TimeSpan.Zero
                && options.SignInLockWindow > TimeSpan.Zero, "Account durations must be positive.")
            .ValidateOnStart();

        // Support contact, required for the password change notice (D-24)
        services.AddOptions<SupportOptions>()
            .Bind(configuration.GetSection(SupportOptions.SectionName))
            .Validate(options => options.Email.Contains('@'), "Support:Email must be an email address.")
            .ValidateOnStart();

        return services;
    }
}
