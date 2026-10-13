using Microsoft.OpenApi.Models;

namespace AdaptIA.API.Extensions;

public static class SwaggerExtensions
{
    public static IServiceCollection AddSwaggerWithAuth(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title       = "AdaptIA API",
                Version     = "v1",
                Description = "API do sistema **AdaptIA** — plataforma de adaptação de material pedagógico para alunos neurodivergentes.",
                Contact     = new OpenApiContact
                {
                    Name  = "AdaptIA",
                    Email = "contato@adaptia.com.br"
                }
            });

            // Autenticação Bearer no Swagger UI
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name         = "Authorization",
                Description  = "JWT Bearer token. Exemplo: **Bearer {seu_token}**",
                In           = ParameterLocation.Header,
                Type         = SecuritySchemeType.ApiKey,
                Scheme       = "Bearer",
                BearerFormat = "JWT"
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id   = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });

        return services;
    }
}
