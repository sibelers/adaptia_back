using AdaptIA.Application.Common;
using AdaptIA.Domain.Entities;
using AdaptIA.Domain.Enums;
using AdaptIA.Domain.Interfaces.Repositories;
using MediatR;

namespace AdaptIA.Application.Features.Schools.Commands.CreateSchool;

public sealed class CreateSchoolCommandHandler(
    ISchoolRepository schoolRepository,
    IUserRepository userRepository)
    : IRequestHandler<CreateSchoolCommand, Result<CreateSchoolResponse>>
{
    public async Task<Result<CreateSchoolResponse>> Handle(
        CreateSchoolCommand request,
        CancellationToken cancellationToken)
    {
        // Valida unicidade de CNPJ
        if (await schoolRepository.ExistsByCnpjAsync(request.Cnpj, cancellationToken))
            return Result.Failure<CreateSchoolResponse>(
                AppError.Conflict($"Já existe uma escola cadastrada com o CNPJ '{request.Cnpj}'."));

        // Valida unicidade de E-mail do Admin
        if (await userRepository.ExistsByEmailAsync(request.AdminEmail, cancellationToken))
            return Result.Failure<CreateSchoolResponse>(
                AppError.Conflict($"Já existe um usuário cadastrado com o e-mail '{request.AdminEmail}'."));

        // Valida unicidade de CPF do Admin
        if (await userRepository.ExistsByCpfAsync(request.AdminCpf, cancellationToken))
            return Result.Failure<CreateSchoolResponse>(
                AppError.Conflict($"Já existe um usuário cadastrado com o CPF '{request.AdminCpf}'."));

        // Cria a entidade School
        var school = School.Create(
            name:    request.Name,
            cnpj:    request.Cnpj,
            address: request.Address,
            city:    request.City,
            state:   request.State,
            phone:   request.Phone);

        await schoolRepository.AddAsync(school, cancellationToken);

        // Cria o usuário Admin da Escola (SchoolAdmin)
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.AdminPassword);

        var adminUser = User.Create(
            name:         request.AdminName,
            email:        request.AdminEmail,
            cpf:          request.AdminCpf,
            passwordHash: passwordHash,
            role:         UserRole.SchoolAdmin,
            schoolId:     school.Id);

        await userRepository.AddAsync(adminUser, cancellationToken);

        // Salva ambos na mesma transação pelo EF Core
        await schoolRepository.SaveChangesAsync(cancellationToken);

        return Result.Success(new CreateSchoolResponse(
            SchoolId:    school.Id,
            SchoolName:  school.Name,
            AdminUserId: adminUser.Id,
            AdminEmail:  adminUser.Email));
    }
}
