using AdaptIA.Application.Common;
using AdaptIA.Application.Features.Schools.Queries.DTOs;
using AdaptIA.Application.Interfaces.Data;
using Dapper;
using MediatR;

namespace AdaptIA.Application.Features.Schools.Queries.GetSchoolById;

public sealed record GetSchoolByIdQuery(Guid Id) : IRequest<Result<SchoolDto>>;

public sealed class GetSchoolByIdQueryHandler(ISqlConnectionFactory sqlConnectionFactory)
    : IRequestHandler<GetSchoolByIdQuery, Result<SchoolDto>>
{
    public async Task<Result<SchoolDto>> Handle(
        GetSchoolByIdQuery request,
        CancellationToken cancellationToken)
    {
        using var connection = sqlConnectionFactory.CreateConnection();

        const string sql = """
            SELECT 
                s."Id",
                s."Name",
                s."Cnpj",
                s."Address",
                s."City",
                s."State",
                s."Phone",
                s."IsActive",
                s."CreatedAt",
                COALESCE(u."Name", '')  AS "AdminName",
                COALESCE(u."Email", '') AS "AdminEmail"
            FROM "Schools" s
            LEFT JOIN "Users" u ON u."SchoolId" = s."Id" AND u."Role" = 'SchoolAdmin'
            WHERE s."Id" = @Id
            """;

        var school = await connection.QueryFirstOrDefaultAsync<SchoolDto>(
            new CommandDefinition(sql, new { request.Id }, cancellationToken: cancellationToken));

        if (school is null)
            return Result.Failure<SchoolDto>(AppError.NotFound("School", request.Id.ToString()));

        return Result.Success(school);
    }
}
