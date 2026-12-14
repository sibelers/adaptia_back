using AdaptIA.Application.Common;
using AdaptIA.Application.Features.Teachers.DTOs;
using AdaptIA.Application.Interfaces.Data;
using Dapper;
using MediatR;

namespace AdaptIA.Application.Features.Teachers.Queries.GetTeacherById;

public sealed record GetTeacherByIdQuery(Guid TeacherUserId) : IRequest<Result<TeacherDto>>;

public sealed class GetTeacherByIdQueryHandler(ISqlConnectionFactory sqlConnectionFactory)
    : IRequestHandler<GetTeacherByIdQuery, Result<TeacherDto>>
{
    public async Task<Result<TeacherDto>> Handle(
        GetTeacherByIdQuery request,
        CancellationToken cancellationToken)
    {
        using var connection = sqlConnectionFactory.CreateConnection();

        const string sqlUser = """
            SELECT 
                u."Id"        AS "UserId",
                u."Name",
                u."Email",
                u."Cpf",
                u."SchoolId",
                s."Name"      AS "SchoolName",
                u."IsActive",
                u."CreatedAt"
            FROM "Users" u
            INNER JOIN "Schools" s ON s."Id" = u."SchoolId"
            WHERE u."Id" = @TeacherUserId AND u."Role" = 'Teacher'
            """;

        var teacherBase = await connection.QueryFirstOrDefaultAsync<TeacherDtoRaw>(
            new CommandDefinition(sqlUser, new { request.TeacherUserId }, cancellationToken: cancellationToken));

        if (teacherBase is null)
            return Result.Failure<TeacherDto>(AppError.NotFound("Teacher", request.TeacherUserId.ToString()));

        const string sqlSubjects = "SELECT \"SubjectName\" FROM \"TeacherSubjects\" WHERE \"TeacherId\" = @TeacherUserId ORDER BY \"SubjectName\"";
        const string sqlYears    = "SELECT \"AcademicYear\" FROM \"TeacherAcademicYears\" WHERE \"TeacherId\" = @TeacherUserId ORDER BY \"AcademicYear\"";

        var subjects = (await connection.QueryAsync<string>(
            new CommandDefinition(sqlSubjects, new { request.TeacherUserId }, cancellationToken: cancellationToken))).ToList();

        var academicYears = (await connection.QueryAsync<string>(
            new CommandDefinition(sqlYears, new { request.TeacherUserId }, cancellationToken: cancellationToken))).ToList();

        return Result.Success(new TeacherDto(
            UserId:        teacherBase.UserId,
            Name:          teacherBase.Name,
            Email:         teacherBase.Email,
            Cpf:           teacherBase.Cpf,
            SchoolId:      teacherBase.SchoolId,
            SchoolName:    teacherBase.SchoolName,
            IsActive:      teacherBase.IsActive,
            CreatedAt:     teacherBase.CreatedAt,
            Subjects:      subjects,
            AcademicYears: academicYears));
    }

    private sealed record TeacherDtoRaw(
        Guid UserId,
        string Name,
        string Email,
        string Cpf,
        Guid SchoolId,
        string SchoolName,
        bool IsActive,
        DateTime CreatedAt);
}
