using System.Text;
using AdaptIA.Infrastructure.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace AdaptIA.API.Extensions;

public static class AuthExtensions
{
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwtOptions = configuration
            .GetSection(JwtOptions.SectionName)
            .Get<JwtOptions>()
            ?? throw new InvalidOperationException("Configurações JWT não encontradas no appsettings.");

        services
            .AddAuthentication(opt =>
            {
                opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                opt.DefaultChallengeScheme    = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(opt =>
            {
                opt.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey        = new SymmetricSecurityKey(
                                                Encoding.UTF8.GetBytes(jwtOptions.SecretKey)),
                    ValidateIssuer          = true,
                    ValidIssuer             = jwtOptions.Issuer,
                    ValidateAudience        = true,
                    ValidAudience           = jwtOptions.Audience,
                    ValidateLifetime        = true,
                    ClockSkew               = TimeSpan.Zero   // Sem tolerância — expira exatamente em 1h
                };
            });

        services.AddAuthorization();

        return services;
    }
}
