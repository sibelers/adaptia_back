using AdaptIA.Application.Common;
using AdaptIA.Application.Features.Schools.Queries.DTOs;
using AdaptIA.Application.Interfaces.Data;
using Dapper;
using MediatR;

namespace AdaptIA.Application.Features.Schools.Queries.ListSchools;

public sealed record ListSchoolsQuery(bool? OnlyActive = true) : IRequest<Result<IEnumerable<SchoolDto>>>;

public sealed class ListSchoolsQueryHandler(ISqlConnectionFactory sqlConnectionFactory)
    : IRequestHandler<ListSchoolsQuery, Result<IEnumerable<SchoolDto>>>
{
    public async Task<Result<IEnumerable<SchoolDto>>> Handle(
        ListSchoolsQuery request,
        CancellationToken cancellationToken)
    {
        using var connection = sqlConnectionFactory.CreateConnection();

        var sql = """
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
            """;

        if (request.OnlyActive == true)
            sql += " WHERE s.\"IsActive\" = true";

        sql += " ORDER BY s.\"Name\" ASC";

        var schools = await connection.QueryAsync<SchoolDto>(
            new CommandDefinition(sql, cancellationToken: cancellationToken));

        return Result.Success(schools);
    }
}
