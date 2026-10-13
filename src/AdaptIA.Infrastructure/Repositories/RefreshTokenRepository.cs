using AdaptIA.Domain.Entities;
using AdaptIA.Domain.Interfaces.Repositories;
using AdaptIA.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AdaptIA.Infrastructure.Repositories;

public sealed class RefreshTokenRepository(AppDbContext context)
    : BaseRepository<RefreshToken>(context), IRefreshTokenRepository
{
    public async Task<RefreshToken?> GetByTokenAsync(
        string token,
        CancellationToken cancellationToken = default)
        => await DbSet
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.Token == token, cancellationToken);

    public async Task RevokeAllUserTokensAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var activeTokens = await DbSet
            .Where(rt => rt.UserId == userId && !rt.IsRevoked)
            .ToListAsync(cancellationToken);

        foreach (var token in activeTokens)
            token.Revoke();

        await Context.SaveChangesAsync(cancellationToken);
    }
}
