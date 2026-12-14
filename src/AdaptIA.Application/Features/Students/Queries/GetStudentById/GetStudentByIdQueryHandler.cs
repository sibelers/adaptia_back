using AdaptIA.Application.Common;
using AdaptIA.Application.Features.Students.DTOs;
using AdaptIA.Application.Interfaces.Data;
using Dapper;
using MediatR;

namespace AdaptIA.Application.Features.Students.Queries.GetStudentById;

public sealed record GetStudentByIdQuery(Guid StudentId) : IRequest<Result<StudentDetailDto>>;

public sealed class GetStudentByIdQueryHandler(ISqlConnectionFactory sqlConnectionFactory)
    : IRequestHandler<GetStudentByIdQuery, Result<StudentDetailDto>>
{
    public async Task<Result<StudentDetailDto>> Handle(
        GetStudentByIdQuery request,
        CancellationToken cancellationToken)
    {
        using var connection = sqlConnectionFactory.CreateConnection();

        const string sql = """
            SELECT 
                s."Id",
                s."Name",
                s."AcademicYear",
                s."BirthDate",
                s."SchoolId",
                sc."Name" AS "SchoolName",
                s."IsActive",
                s."CreatedAt",
                p."Cid",
                p."Interests",
                p."SensitivitiesAndTriggers",
                p."ExternalSupport",
                p."CommunicationPreferences",
                p."GuardianName",
                p."GuardianPhone",
                p."GuardianEmail",
                p."GuardianRelationship",
                p."ObservedNeurodivergence",
                p."AccommodationsNeeded",
                p."ReadingWritingLevel",
                p."GeneralNotes",
                p."UpdatedAt"
            FROM "Students" s
            INNER JOIN "Schools" sc ON sc."Id" = s."SchoolId"
            LEFT JOIN "StudentProfiles" p ON p."StudentId" = s."Id"
            WHERE s."Id" = @StudentId
            """;

        var row = await connection.QueryFirstOrDefaultAsync<StudentFullRow>(
            new CommandDefinition(sql, new { request.StudentId }, cancellationToken: cancellationToken));

        if (row is null)
            return Result.Failure<StudentDetailDto>(AppError.NotFound("Student", request.StudentId.ToString()));

        StudentProfileDto? profileDto = null;
        if (row.Cid != null || row.Interests != null || row.ObservedNeurodivergence != null ||
            row.AccommodationsNeeded != null || row.GuardianName != null || row.GeneralNotes != null)
        {
            profileDto = new StudentProfileDto(
                Cid:                      row.Cid,
                Interests:                row.Interests,
                SensitivitiesAndTriggers: row.SensitivitiesAndTriggers,
                ExternalSupport:          row.ExternalSupport,
                CommunicationPreferences: row.CommunicationPreferences,
                GuardianName:             row.GuardianName,
                GuardianPhone:            row.GuardianPhone,
                GuardianEmail:            row.GuardianEmail,
                GuardianRelationship:     row.GuardianRelationship,
                ObservedNeurodivergence:  row.ObservedNeurodivergence,
                AccommodationsNeeded:     row.AccommodationsNeeded,
                ReadingWritingLevel:      row.ReadingWritingLevel,
                GeneralNotes:             row.GeneralNotes,
                UpdatedAt:                row.UpdatedAt);
        }

        return Result.Success(new StudentDetailDto(
            Id:           row.Id,
            Name:         row.Name,
            AcademicYear: row.AcademicYear,
            BirthDate:    row.BirthDate,
            SchoolId:     row.SchoolId,
            SchoolName:   row.SchoolName,
            IsActive:     row.IsActive,
            CreatedAt:    row.CreatedAt,
            Profile:      profileDto));
    }

    private sealed record StudentFullRow(
        Guid Id,
        string Name,
        string AcademicYear,
        DateOnly? BirthDate,
        Guid SchoolId,
        string SchoolName,
        bool IsActive,
        DateTime CreatedAt,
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
}
