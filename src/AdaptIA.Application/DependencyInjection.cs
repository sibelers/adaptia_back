using AdaptIA.Application.Interfaces.Services;
using AdaptIA.Application.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace AdaptIA.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // MediatR
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

        // Services
        services.AddScoped<IAuthService, AuthService>();

        // FluentValidation — auto-descobre todos os validators do assembly
        services.AddValidatorsFromAssembly(
            typeof(DependencyInjection).Assembly,
            includeInternalTypes: true);

        return services;
    }
}
