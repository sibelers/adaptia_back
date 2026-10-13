using AdaptIA.Application.Common;
using MediatR;

namespace AdaptIA.Application.Features.Teachers.Commands.CreateTeacher;

public sealed record CreateTeacherResponse(
    Guid TeacherUserId,
    string Name,
    string Email,
    Guid SchoolId);

public sealed record CreateTeacherCommand(
    string Name,
    string Email,
    string Cpf,
    string Password,
    Guid SchoolId,
    List<string> Subjects,
    List<string> AcademicYears) : IRequest<Result<CreateTeacherResponse>>;
