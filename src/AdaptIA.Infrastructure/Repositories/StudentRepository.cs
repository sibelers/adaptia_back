using AdaptIA.Domain.Entities;
using AdaptIA.Domain.Interfaces.Repositories;
using AdaptIA.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AdaptIA.Infrastructure.Repositories;

public sealed class StudentRepository(AppDbContext context)
    : BaseRepository<Student>(context), IStudentRepository
{
    public async Task<Student?> GetWithProfileAsync(Guid studentId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(s => s.Profile)
            .Include(s => s.School)
            .FirstOrDefaultAsync(s => s.Id == studentId, cancellationToken);
    }
}
