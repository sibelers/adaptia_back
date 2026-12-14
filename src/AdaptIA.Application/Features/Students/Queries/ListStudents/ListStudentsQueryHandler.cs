using AdaptIA.Application.Common;
using AdaptIA.Application.Features.Students.DTOs;
using AdaptIA.Application.Interfaces.Data;
using Dapper;
using MediatR;

namespace AdaptIA.Application.Features.Students.Queries.ListStudents;

public sealed record ListStudentsQuery(
    Guid SchoolId,
    string? AcademicYear = null,
    bool OnlyActive = true) : IRequest<Result<IEnumerable<StudentSummaryDto>>>;

public sealed class ListStudentsQueryHandler(ISqlConnectionFactory sqlConnectionFactory)
    : IRequestHandler<ListStudentsQuery, Result<IEnumerable<StudentSummaryDto>>>
{
    public async Task<Result<IEnumerable<StudentSummaryDto>>> Handle(
        ListStudentsQuery request,
        CancellationToken cancellationToken)
    {
        using var connection = sqlConnectionFactory.CreateConnection();

        var sql = """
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
                p."ObservedNeurodivergence"
            FROM "Students" s
            INNER JOIN "Schools" sc ON sc."Id" = s."SchoolId"
            LEFT JOIN "StudentProfiles" p ON p."StudentId" = s."Id"
            WHERE s."SchoolId" = @SchoolId
            """;

        if (request.OnlyActive)
            sql += " AND s.\"IsActive\" = true";

        if (!string.IsNullOrWhiteSpace(request.AcademicYear))
            sql += " AND s.\"AcademicYear\" = @AcademicYear";

        sql += " ORDER BY s.\"AcademicYear\" ASC, s.\"Name\" ASC";

        var students = await connection.QueryAsync<StudentSummaryDto>(
            new CommandDefinition(sql, new { request.SchoolId, request.AcademicYear }, cancellationToken: cancellationToken));

        return Result.Success(students);
    }
}
