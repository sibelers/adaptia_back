namespace AdaptIA.Application.Features.Teachers.DTOs;

public sealed record TeacherDto(
    Guid UserId,
    string Name,
    string Email,
    string Cpf,
    Guid SchoolId,
    string SchoolName,
    bool IsActive,
    DateTime CreatedAt,
    List<string> Subjects,
    List<string> AcademicYears);
