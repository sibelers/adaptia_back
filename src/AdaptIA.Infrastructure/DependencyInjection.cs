using AdaptIA.Application.Interfaces.Data;
using AdaptIA.Application.Interfaces.Services;
using AdaptIA.Domain.Interfaces.Repositories;
using AdaptIA.Infrastructure.Data;
using AdaptIA.Infrastructure.Options;
using AdaptIA.Infrastructure.Persistence;
using AdaptIA.Infrastructure.Repositories;
using AdaptIA.Infrastructure.Services;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AdaptIA.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ── Database (EF Core) ────────────────────────────────────────────
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                npgsql => npgsql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));

        // ── Dapper Connection Factory ─────────────────────────────────────
        SqlMapper.AddTypeHandler(new DateOnlyTypeHandler());
        services.AddSingleton<ISqlConnectionFactory, SqlConnectionFactory>();

        // ── Options ───────────────────────────────────────────────────────
        services.Configure<JwtOptions>(
            configuration.GetSection(JwtOptions.SectionName));

        // ── Repositories (EF Core) ────────────────────────────────────────
        services.AddScoped<IUserRepository,         UserRepository>();
        services.AddScoped<ITeacherRepository,      TeacherRepository>();
        services.AddScoped<IStudentRepository,      StudentRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<ISchoolRepository,       SchoolRepository>();

        // ── Services ──────────────────────────────────────────────────────
        services.AddScoped<IJwtService, JwtService>();

        return services;
    }
}
