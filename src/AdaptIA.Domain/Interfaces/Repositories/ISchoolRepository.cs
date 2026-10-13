using AdaptIA.Domain.Entities;

namespace AdaptIA.Domain.Interfaces.Repositories;

public interface ISchoolRepository : IBaseRepository<School>
{
    Task<bool> ExistsByCnpjAsync(string cnpj, CancellationToken cancellationToken = default);
}
