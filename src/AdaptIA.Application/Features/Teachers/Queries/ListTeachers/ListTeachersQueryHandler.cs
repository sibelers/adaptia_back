using AdaptIA.Application.Common;
using AdaptIA.Application.Features.Teachers.DTOs;
using AdaptIA.Application.Interfaces.Data;
using Dapper;
using MediatR;

namespace AdaptIA.Application.Features.Teachers.Queries.ListTeachers;

public sealed record ListTeachersQuery(Guid SchoolId, bool OnlyActive = true)
    : IRequest<Result<IEnumerable<TeacherDto>>>;

public sealed class ListTeachersQueryHandler(ISqlConnectionFactory sqlConnectionFactory)
    : IRequestHandler<ListTeachersQuery, Result<IEnumerable<TeacherDto>>>
{
    public async Task<Result<IEnumerable<TeacherDto>>> Handle(
        ListTeachersQuery request,
        CancellationToken cancellationToken)
    {
        using var connection = sqlConnectionFactory.CreateConnection();

        var sql = """
            SELECT 
                u."Id"        AS "UserId",
                u."Name",
                u."Email",
                u."Cpf",
                u."SchoolId",
                s."Name"      AS "SchoolName",
                u."IsActive",
                u."CreatedAt",
                ts."SubjectName",
                tay."AcademicYear"
            FROM "Users" u
            INNER JOIN "Schools" s ON s."Id" = u."SchoolId"
            LEFT JOIN "TeacherSubjects" ts ON ts."TeacherId" = u."Id"
            LEFT JOIN "TeacherAcademicYears" tay ON tay."TeacherId" = u."Id"
            WHERE u."Role" = 'Teacher' AND u."SchoolId" = @SchoolId
            """;

        if (request.OnlyActive)
            sql += " AND u.\"IsActive\" = true";

        sql += " ORDER BY u.\"Name\" ASC";

        var teacherMap = new Dictionary<Guid, TeacherDtoBuilder>();

        await connection.QueryAsync<TeacherFlatRow, string?, string?, TeacherDtoBuilder>(
            sql,
            (row, subject, academicYear) =>
            {
                if (!teacherMap.TryGetValue(row.UserId, out var builder))
                {
                    builder = new TeacherDtoBuilder(row);
                    teacherMap.Add(row.UserId, builder);
                }

                if (!string.IsNullOrEmpty(subject))
                    builder.Subjects.Add(subject);

                if (!string.IsNullOrEmpty(academicYear))
                    builder.AcademicYears.Add(academicYear);

                return builder;
            },
            new { request.SchoolId },
            splitOn: "SubjectName,AcademicYear");

        var resultList = teacherMap.Values
            .Select(b => b.ToDto())
            .ToList();

        return Result.Success<IEnumerable<TeacherDto>>(resultList);
    }

    private sealed record TeacherFlatRow(
        Guid UserId,
        string Name,
        string Email,
        string Cpf,
        Guid SchoolId,
        string SchoolName,
        bool IsActive,
        DateTime CreatedAt);

    private sealed class TeacherDtoBuilder(TeacherFlatRow row)
    {
        public TeacherFlatRow Row { get; } = row;
        public HashSet<string> Subjects { get; } = [];
        public HashSet<string> AcademicYears { get; } = [];

        public TeacherDto ToDto() => new(
            UserId:        Row.UserId,
            Name:          Row.Name,
            Email:         Row.Email,
            Cpf:           Row.Cpf,
            SchoolId:      Row.SchoolId,
            SchoolName:    Row.SchoolName,
            IsActive:      Row.IsActive,
            CreatedAt:     Row.CreatedAt,
            Subjects:      Subjects.OrderBy(x => x).ToList(),
            AcademicYears: AcademicYears.OrderBy(x => x).ToList());
    }
}
