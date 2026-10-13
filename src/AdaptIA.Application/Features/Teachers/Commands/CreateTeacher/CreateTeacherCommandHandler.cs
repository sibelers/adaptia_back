using AdaptIA.Application.Common;
using AdaptIA.Domain.Entities;
using AdaptIA.Domain.Enums;
using AdaptIA.Domain.Interfaces.Repositories;
using MediatR;

namespace AdaptIA.Application.Features.Teachers.Commands.CreateTeacher;

public sealed class CreateTeacherCommandHandler(
    IUserRepository userRepository,
    ITeacherRepository teacherRepository,
    ISchoolRepository schoolRepository)
    : IRequestHandler<CreateTeacherCommand, Result<CreateTeacherResponse>>
{
    public async Task<Result<CreateTeacherResponse>> Handle(
        CreateTeacherCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Valida existência da escola
        var school = await schoolRepository.GetByIdAsync(request.SchoolId, cancellationToken);
        if (school is null || !school.IsActive)
            return Result.Failure<CreateTeacherResponse>(AppError.NotFound("School", request.SchoolId.ToString()));

        // 2. Valida unicidade de E-mail
        if (await userRepository.ExistsByEmailAsync(request.Email, cancellationToken))
            return Result.Failure<CreateTeacherResponse>(
                AppError.Conflict($"Já existe um usuário cadastrado com o e-mail '{request.Email}'."));

        // 3. Valida unicidade de CPF
        if (await userRepository.ExistsByCpfAsync(request.Cpf, cancellationToken))
            return Result.Failure<CreateTeacherResponse>(
                AppError.Conflict($"Já existe um usuário cadastrado com o CPF '{request.Cpf}'."));

        // 4. Cria o User com role Teacher
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        var user = User.Create(
            name:         request.Name,
            email:        request.Email,
            cpf:          request.Cpf,
            passwordHash: passwordHash,
            role:         UserRole.Teacher,
            schoolId:     request.SchoolId);

        await userRepository.AddAsync(user, cancellationToken);

        // 5. Cria a entidade Teacher (1:1) com N matérias e N anos letivos
        var teacher = Teacher.Create(user.Id, request.Subjects, request.AcademicYears);
        await teacherRepository.AddAsync(teacher, cancellationToken);

        // 6. Salva tudo na mesma transação pelo EF Core
        await teacherRepository.SaveChangesAsync(cancellationToken);

        return Result.Success(new CreateTeacherResponse(
            TeacherUserId: user.Id,
            Name:          user.Name,
            Email:         user.Email,
            SchoolId:      user.SchoolId!.Value));
    }
}
