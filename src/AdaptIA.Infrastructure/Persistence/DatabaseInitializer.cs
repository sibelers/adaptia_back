using System.Net.Mail;
using AdaptIA.Domain.Entities;
using AdaptIA.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AdaptIA.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(
        IServiceProvider services,
        IConfiguration configuration,
        CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await dbContext.Database.MigrateAsync(cancellationToken);

        var adminSection = configuration.GetSection("InitialAdmin");
        if (!adminSection.GetChildren().Any())
            return;

        var name = adminSection["Name"]?.Trim();
        var email = adminSection["Email"]?.Trim().ToLowerInvariant();
        var cpf = User.CleanCpf(adminSection["Cpf"] ?? string.Empty);
        var password = adminSection["Password"];

        if (string.IsNullOrWhiteSpace(name)
            || string.IsNullOrWhiteSpace(email)
            || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "InitialAdmin requer Name, Email, Cpf e Password configurados.");
        }

        if (name.Length > 200
            || email.Length > 256
            || !MailAddress.TryCreate(email, out _)
            || cpf.Length != 11
            || password.Length < 12)
        {
            throw new InvalidOperationException(
                "InitialAdmin contém dados inválidos; informe nome, e-mail válido, CPF com 11 dígitos e senha com ao menos 12 caracteres.");
        }

        var existingUser = await dbContext.Users
            .SingleOrDefaultAsync(user => user.Email == email, cancellationToken);

        if (existingUser is not null)
        {
            if (existingUser.Role != UserRole.SystemAdmin)
            {
                throw new InvalidOperationException(
                    $"O e-mail configurado em InitialAdmin já pertence a um usuário que não é SystemAdmin: '{email}'.");
            }

            return;
        }

        var cpfInUse = await dbContext.Users
            .AnyAsync(user => user.Cpf == cpf, cancellationToken);

        if (cpfInUse)
        {
            throw new InvalidOperationException(
                "O CPF configurado em InitialAdmin já pertence a outro usuário.");
        }

        dbContext.Users.Add(User.Create(
            name,
            email,
            cpf,
            BCrypt.Net.BCrypt.HashPassword(password),
            UserRole.SystemAdmin));

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
