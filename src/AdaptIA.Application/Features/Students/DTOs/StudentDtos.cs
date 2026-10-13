namespace AdaptIA.Application.Features.Students.DTOs;

public sealed record StudentSummaryDto(
    Guid Id,
    string Name,
    string AcademicYear,
    DateOnly? BirthDate,
    Guid SchoolId,
    string SchoolName,
    bool IsActive,
    DateTime CreatedAt,
    string? Cid,
    string? ObservedNeurodivergence);

public sealed record StudentProfileDto(
    string? Cid,
    string? Interests,
    string? SensitivitiesAndTriggers,
    string? ExternalSupport,
    string? CommunicationPreferences,
    string? GuardianName,
    string? GuardianPhone,
    string? GuardianEmail,
    string? GuardianRelationship,
    string? ObservedNeurodivergence,
    string? AccommodationsNeeded,
    string? ReadingWritingLevel,
    string? GeneralNotes,
    DateTime? UpdatedAt);

public sealed record StudentDetailDto(
    Guid Id,
    string Name,
    string AcademicYear,
    DateOnly? BirthDate,
    Guid SchoolId,
    string SchoolName,
    bool IsActive,
    DateTime CreatedAt,
    StudentProfileDto? Profile);
