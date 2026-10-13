using AdaptIA.Application.Common;
using MediatR;

namespace AdaptIA.Application.Features.Schools.Commands.CreateSchool;

public sealed record CreateSchoolResponse(
    Guid SchoolId,
    string SchoolName,
    Guid AdminUserId,
    string AdminEmail);

public sealed record CreateSchoolCommand(
    string Name,
    string Cnpj,
    string Address,
    string City,
    string State,
    string? Phone,
    string AdminName,
    string AdminEmail,
    string AdminCpf,
    string AdminPassword) : IRequest<Result<CreateSchoolResponse>>;
