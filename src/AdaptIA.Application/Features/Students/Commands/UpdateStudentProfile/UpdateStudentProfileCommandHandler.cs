using AdaptIA.Application.Common;
using AdaptIA.Domain.Entities;
using AdaptIA.Domain.Interfaces.Repositories;
using MediatR;

namespace AdaptIA.Application.Features.Students.Commands.UpdateStudentProfile;

public sealed class UpdateStudentProfileCommandHandler(IStudentRepository studentRepository)
    : IRequestHandler<UpdateStudentProfileCommand, Result>
{
    public async Task<Result> Handle(
        UpdateStudentProfileCommand request,
        CancellationToken cancellationToken)
    {
        var student = await studentRepository.GetWithProfileAsync(request.StudentId, cancellationToken);
        if (student is null)
            return Result.Failure(AppError.NotFound("Student", request.StudentId.ToString()));

        if (student.Profile is null)
        {
            var newProfile = StudentProfile.Create(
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

            student.SetProfile(newProfile);
        }
        else
        {
            student.Profile.Update(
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
        }

        studentRepository.Update(student);
        await studentRepository.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
