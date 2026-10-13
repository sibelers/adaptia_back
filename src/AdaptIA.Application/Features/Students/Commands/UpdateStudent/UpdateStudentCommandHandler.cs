using AdaptIA.Application.Common;
using AdaptIA.Domain.Interfaces.Repositories;
using MediatR;

namespace AdaptIA.Application.Features.Students.Commands.UpdateStudent;

public sealed class UpdateStudentCommandHandler(IStudentRepository studentRepository)
    : IRequestHandler<UpdateStudentCommand, Result>
{
    public async Task<Result> Handle(
        UpdateStudentCommand request,
        CancellationToken cancellationToken)
    {
        var student = await studentRepository.GetByIdAsync(request.StudentId, cancellationToken);
        if (student is null)
            return Result.Failure(AppError.NotFound("Student", request.StudentId.ToString()));

        student.Update(request.Name, request.AcademicYear, request.BirthDate);
        studentRepository.Update(student);

        await studentRepository.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
