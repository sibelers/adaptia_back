using AdaptIA.Domain.Entities;
using AdaptIA.Domain.Interfaces.Repositories;
using AdaptIA.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AdaptIA.Infrastructure.Repositories;

public sealed class SchoolRepository(AppDbContext context)
    : BaseRepository<School>(context), ISchoolRepository
{
    public async Task<bool> ExistsByCnpjAsync(string cnpj, CancellationToken cancellationToken = default)
        => await DbSet.AnyAsync(s => s.Cnpj == cnpj, cancellationToken);
}
