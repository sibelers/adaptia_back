using AdaptIA.Domain.Entities;
using AdaptIA.Domain.Interfaces.Repositories;
using AdaptIA.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AdaptIA.Infrastructure.Repositories;

public sealed class TeacherRepository(AppDbContext context)
    : BaseRepository<Teacher>(context), ITeacherRepository
{
    public async Task<Teacher?> GetWithDetailsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(t => t.User)
            .Include(t => t.Subjects)
            .Include(t => t.AcademicYears)
            .FirstOrDefaultAsync(t => t.UserId == userId, cancellationToken);
    }
}
