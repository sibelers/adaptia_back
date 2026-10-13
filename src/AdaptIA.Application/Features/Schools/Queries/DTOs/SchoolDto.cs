namespace AdaptIA.Application.Features.Schools.Queries.DTOs;

public sealed record SchoolDto(
    Guid Id,
    string Name,
    string Cnpj,
    string Address,
    string City,
    string State,
    string? Phone,
    bool IsActive,
    DateTime CreatedAt,
    string AdminName,
    string AdminEmail);
