using AdaptIA.Application.Common;
using MediatR;

namespace AdaptIA.Application.Features.Teachers.Commands.UpdateTeacher;

public sealed record UpdateTeacherCommand(
    Guid TeacherUserId,
    string Name,
    string Email,
    string Cpf,
    List<string> Subjects,
    List<string> AcademicYears) : IRequest<Result>;
