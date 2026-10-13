using AdaptIA.Domain.Entities;

namespace AdaptIA.Domain.Interfaces.Repositories;

public interface ITeacherRepository : IBaseRepository<Teacher>
{
    Task<Teacher?> GetWithDetailsAsync(Guid userId, CancellationToken cancellationToken = default);
}
