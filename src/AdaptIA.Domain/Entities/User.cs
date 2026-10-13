using AdaptIA.Domain.Enums;

namespace AdaptIA.Domain.Entities;

public sealed class User
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Cpf { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public UserRole Role { get; private set; }
    public Guid? SchoolId { get; private set; }
    public School? School { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public ICollection<RefreshToken> RefreshTokens { get; private set; } = [];

    // 1:1 with Teacher (null when Role != Teacher)
    public Teacher? Teacher { get; private set; }

    private User() { } // EF Core

    public static User Create(
        string name,
        string email,
        string cpf,
        string passwordHash,
        UserRole role,
        Guid? schoolId = null)
    {
        return new User
        {
            Id           = Guid.NewGuid(),
            Name         = name,
            Email        = email.ToLowerInvariant(),
            Cpf          = CleanCpf(cpf),
            PasswordHash = passwordHash,
            Role         = role,
            SchoolId     = schoolId,
            IsActive     = true,
            CreatedAt    = DateTime.UtcNow
        };
    }

    public void UpdatePassword(string newPasswordHash)
    {
        PasswordHash = newPasswordHash;
        UpdatedAt    = DateTime.UtcNow;
    }

    public void UpdateProfile(string name, string email, string cpf)
    {
        Name      = name;
        Email     = email.ToLowerInvariant();
        Cpf       = CleanCpf(cpf);
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate() { IsActive = false; UpdatedAt = DateTime.UtcNow; }
    public void Activate()   { IsActive = true;  UpdatedAt = DateTime.UtcNow; }

    public static string CleanCpf(string cpf) =>
        new(cpf.Where(char.IsDigit).ToArray());
}
