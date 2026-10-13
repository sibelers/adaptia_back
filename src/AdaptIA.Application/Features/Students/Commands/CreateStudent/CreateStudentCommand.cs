using AdaptIA.Application.Common;
using MediatR;

namespace AdaptIA.Application.Features.Students.Commands.CreateStudent;

public sealed record CreateStudentResponse(
    Guid StudentId,
    string Name,
    string AcademicYear,
    Guid SchoolId);

public sealed record CreateStudentCommand(
    string Name,
    Guid SchoolId,
    string AcademicYear,
    DateOnly? BirthDate = null,
    // Perfil inicial opcional
    string? Cid = null,
    string? Interests = null,
    string? SensitivitiesAndTriggers = null,
    string? ExternalSupport = null,
    string? CommunicationPreferences = null,
    string? GuardianName = null,
    string? GuardianPhone = null,
    string? GuardianEmail = null,
    string? GuardianRelationship = null,
    string? ObservedNeurodivergence = null,
    string? AccommodationsNeeded = null,
    string? ReadingWritingLevel = null,
    string? GeneralNotes = null) : IRequest<Result<CreateStudentResponse>>;
