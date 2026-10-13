using AdaptIA.Domain.Entities;

namespace AdaptIA.Domain.Interfaces.Repositories;

public interface IStudentRepository : IBaseRepository<Student>
{
    Task<Student?> GetWithProfileAsync(Guid studentId, CancellationToken cancellationToken = default);
}
