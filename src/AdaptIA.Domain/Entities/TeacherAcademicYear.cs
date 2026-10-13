namespace AdaptIA.Domain.Entities;

public sealed class TeacherAcademicYear
{
    public Guid Id { get; private set; }
    public Guid TeacherId { get; private set; }
    public Teacher Teacher { get; private set; } = null!;
    public string AcademicYear { get; private set; } = string.Empty;

    private TeacherAcademicYear() { } // EF Core

    public static TeacherAcademicYear Create(Guid teacherId, string academicYear)
    {
        return new TeacherAcademicYear
        {
            Id           = Guid.NewGuid(),
            TeacherId    = teacherId,
            AcademicYear = academicYear.Trim()
        };
    }
}
