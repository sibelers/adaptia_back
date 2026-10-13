using AdaptIA.Application.Common;
using MediatR;

namespace AdaptIA.Application.Features.Students.Commands.UpdateStudentProfile;

public sealed record UpdateStudentProfileCommand(
    Guid StudentId,
    // Perfil Familiar
    string? Cid,
    string? Interests,
    string? SensitivitiesAndTriggers,
    string? ExternalSupport,
    string? CommunicationPreferences,
    string? GuardianName,
    string? GuardianPhone,
    string? GuardianEmail,
    string? GuardianRelationship,
    // Perfil Escolar
    string? ObservedNeurodivergence,
    string? AccommodationsNeeded,
    string? ReadingWritingLevel,
    string? GeneralNotes) : IRequest<Result>;
