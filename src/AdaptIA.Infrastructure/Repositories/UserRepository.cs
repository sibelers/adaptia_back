using AdaptIA.Domain.Entities;
using AdaptIA.Domain.Interfaces.Repositories;
using AdaptIA.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AdaptIA.Infrastructure.Repositories;

public sealed class UserRepository(AppDbContext context)
    : BaseRepository<User>(context), IUserRepository
{
    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        => await DbSet
            .FirstOrDefaultAsync(u => u.Email == email.ToLowerInvariant(), cancellationToken);

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
        => await DbSet
            .AnyAsync(u => u.Email == email.ToLowerInvariant(), cancellationToken);

    public async Task<bool> ExistsByCpfAsync(string cpf, CancellationToken cancellationToken = default)
    {
        var cleaned = User.CleanCpf(cpf);
        return await DbSet.AnyAsync(u => u.Cpf == cleaned, cancellationToken);
    }
}
