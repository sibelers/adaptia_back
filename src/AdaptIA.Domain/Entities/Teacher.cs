namespace AdaptIA.Domain.Entities;

/// <summary>
/// Dados específicos de um professor. Todo Teacher tem um User correspondente (1:1).
/// </summary>
public sealed class Teacher
{
    public Guid UserId { get; private set; } // PK + FK
    public User User { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public ICollection<TeacherSubject> Subjects { get; private set; } = [];
    public ICollection<TeacherAcademicYear> AcademicYears { get; private set; } = [];

    private Teacher() { } // EF Core

    public static Teacher Create(
        Guid userId,
        IEnumerable<string> subjects,
        IEnumerable<string> academicYears)
    {
        var teacher = new Teacher
        {
            UserId    = userId,
            CreatedAt = DateTime.UtcNow
        };

        foreach (var subject in subjects.Distinct())
            teacher.Subjects.Add(TeacherSubject.Create(userId, subject));

        foreach (var year in academicYears.Distinct())
            teacher.AcademicYears.Add(TeacherAcademicYear.Create(userId, year));

        return teacher;
    }

    public void UpdateSubjectsAndAcademicYears(
        IEnumerable<string> newSubjects,
        IEnumerable<string> newAcademicYears)
    {
        Subjects.Clear();
        foreach (var subject in newSubjects.Distinct())
            Subjects.Add(TeacherSubject.Create(UserId, subject));

        AcademicYears.Clear();
        foreach (var year in newAcademicYears.Distinct())
            AcademicYears.Add(TeacherAcademicYear.Create(UserId, year));

        UpdatedAt = DateTime.UtcNow;
    }
}
