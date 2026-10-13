using AdaptIA.Application.Common;
using AdaptIA.Domain.Entities;
using AdaptIA.Domain.Interfaces.Repositories;
using MediatR;

namespace AdaptIA.Application.Features.Teachers.Commands.UpdateTeacher;

public sealed class UpdateTeacherCommandHandler(
    IUserRepository userRepository,
    ITeacherRepository teacherRepository)
    : IRequestHandler<UpdateTeacherCommand, Result>
{
    public async Task<Result> Handle(
        UpdateTeacherCommand request,
        CancellationToken cancellationToken)
    {
        var teacher = await teacherRepository.GetWithDetailsAsync(request.TeacherUserId, cancellationToken);
        if (teacher is null || teacher.User is null)
            return Result.Failure(AppError.NotFound("Teacher", request.TeacherUserId.ToString()));

        // Valida unicidade de Email se mudou
        if (!string.Equals(teacher.User.Email, request.Email, StringComparison.OrdinalIgnoreCase) &&
            await userRepository.ExistsByEmailAsync(request.Email, cancellationToken))
        {
            return Result.Failure(AppError.Conflict($"Já existe um usuário com o e-mail '{request.Email}'."));
        }

        // Valida unicidade de CPF se mudou
        var cleanedCpf = User.CleanCpf(request.Cpf);
        if (teacher.User.Cpf != cleanedCpf &&
            await userRepository.ExistsByCpfAsync(request.Cpf, cancellationToken))
        {
            return Result.Failure(AppError.Conflict($"Já existe um usuário com o CPF '{request.Cpf}'."));
        }

        // Atualiza perfil do User e matérias/anos do Teacher
        teacher.User.UpdateProfile(request.Name, request.Email, request.Cpf);
        teacher.UpdateSubjectsAndAcademicYears(request.Subjects, request.AcademicYears);

        userRepository.Update(teacher.User);
        teacherRepository.Update(teacher);

        await teacherRepository.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
