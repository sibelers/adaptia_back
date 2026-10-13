namespace AdaptIA.Domain.Entities;

/// <summary>
/// Aluno cadastrado na escola. Entidade independente (não realiza login no sistema).
/// Possui relacionamento 1:1 com StudentProfile (perfil familiar e escolar para a IA).
/// </summary>
public sealed class Student
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public Guid SchoolId { get; private set; }
    public School School { get; private set; } = null!;
    public string AcademicYear { get; private set; } = string.Empty;
    public DateOnly? BirthDate { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // Relação 1:1 com StudentProfile
    public StudentProfile? Profile { get; private set; }

    private Student() { } // EF Core

    public static Student Create(
        string name,
        Guid schoolId,
        string academicYear,
        DateOnly? birthDate = null)
    {
        return new Student
        {
            Id           = Guid.NewGuid(),
            Name         = name.Trim(),
            SchoolId     = schoolId,
            AcademicYear = academicYear.Trim(),
            BirthDate    = birthDate,
            IsActive     = true,
            CreatedAt    = DateTime.UtcNow
        };
    }

    public void Update(string name, string academicYear, DateOnly? birthDate)
    {
        Name         = name.Trim();
        AcademicYear = academicYear.Trim();
        BirthDate    = birthDate;
        UpdatedAt    = DateTime.UtcNow;
    }

    public void SetProfile(StudentProfile profile)
    {
        Profile = profile;
    }

    public void Deactivate() { IsActive = false; UpdatedAt = DateTime.UtcNow; }
    public void Activate()   { IsActive = true;  UpdatedAt = DateTime.UtcNow; }
}
