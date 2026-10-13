namespace AdaptIA.Domain.Entities;

public sealed class TeacherSubject
{
    public Guid Id { get; private set; }
    public Guid TeacherId { get; private set; }
    public Teacher Teacher { get; private set; } = null!;
    public string SubjectName { get; private set; } = string.Empty;

    private TeacherSubject() { } // EF Core

    public static TeacherSubject Create(Guid teacherId, string subjectName)
    {
        return new TeacherSubject
        {
            Id          = Guid.NewGuid(),
            TeacherId   = teacherId,
            SubjectName = subjectName.Trim()
        };
    }
}
