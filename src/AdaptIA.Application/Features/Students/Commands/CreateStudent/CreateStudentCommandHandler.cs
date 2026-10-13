using AdaptIA.Application.Common;
using AdaptIA.Domain.Entities;
using AdaptIA.Domain.Interfaces.Repositories;
using MediatR;

namespace AdaptIA.Application.Features.Students.Commands.CreateStudent;

public sealed class CreateStudentCommandHandler(
    IStudentRepository studentRepository,
    ISchoolRepository schoolRepository)
    : IRequestHandler<CreateStudentCommand, Result<CreateStudentResponse>>
{
    public async Task<Result<CreateStudentResponse>> Handle(
        CreateStudentCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Valida existência e ativação da escola
        var school = await schoolRepository.GetByIdAsync(request.SchoolId, cancellationToken);
        if (school is null || !school.IsActive)
            return Result.Failure<CreateStudentResponse>(AppError.NotFound("School", request.SchoolId.ToString()));

        // 2. Cria o aluno
        var student = Student.Create(
            name:         request.Name,
            schoolId:     request.SchoolId,
            academicYear: request.AcademicYear,
            birthDate:    request.BirthDate);

        // 3. Cria o perfil associado 1:1
        var profile = StudentProfile.Create(
            studentId:                student.Id,
            cid:                      request.Cid,
            interests:                request.Interests,
            sensitivitiesAndTriggers: request.SensitivitiesAndTriggers,
            externalSupport:          request.ExternalSupport,
            communicationPreferences: request.CommunicationPreferences,
            guardianName:             request.GuardianName,
            guardianPhone:            request.GuardianPhone,
            guardianEmail:            request.GuardianEmail,
            guardianRelationship:     request.GuardianRelationship,
            observedNeurodivergence:  request.ObservedNeurodivergence,
            accommodationsNeeded:     request.AccommodationsNeeded,
            readingWritingLevel:      request.ReadingWritingLevel,
            generalNotes:             request.GeneralNotes);

        student.SetProfile(profile);

        await studentRepository.AddAsync(student, cancellationToken);
        await studentRepository.SaveChangesAsync(cancellationToken);

        return Result.Success(new CreateStudentResponse(
            StudentId:    student.Id,
            Name:         student.Name,
            AcademicYear: student.AcademicYear,
            SchoolId:     student.SchoolId));
    }
}
