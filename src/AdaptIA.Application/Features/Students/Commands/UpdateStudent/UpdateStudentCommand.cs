using AdaptIA.Application.Common;
using MediatR;

namespace AdaptIA.Application.Features.Students.Commands.UpdateStudent;

public sealed record UpdateStudentCommand(
    Guid StudentId,
    string Name,
    string AcademicYear,
    DateOnly? BirthDate) : IRequest<Result>;
