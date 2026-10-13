using AdaptIA.Application.Common;
using AdaptIA.Application.DTOs.Auth;
using AdaptIA.Application.Interfaces.Services;
using AdaptIA.Domain.Entities;
using AdaptIA.Domain.Interfaces.Repositories;

namespace AdaptIA.Application.Services;

public sealed class AuthService(
    IUserRepository userRepository,
    IRefreshTokenRepository refreshTokenRepository,
    IJwtService jwtService) : IAuthService
{
    private const int RefreshTokenExpirationDays    = 7;
    private const int AccessTokenExpirationSeconds  = 3600; // 1 hora

    // ── Login ─────────────────────────────────────────────────────────────

    public async Task<Result<LoginResponse>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByEmailAsync(request.Email, cancellationToken);

        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return Result.Failure<LoginResponse>(AppError.InvalidCredentials);

        if (!user.IsActive)
            return Result.Failure<LoginResponse>(AppError.UserInactive);

        return await IssueTokenPairAsync(user, cancellationToken);
    }

    // ── Refresh ───────────────────────────────────────────────────────────

    public async Task<Result<LoginResponse>> RefreshTokenAsync(
        RefreshTokenRequest request,
        CancellationToken cancellationToken = default)
    {
        var existing = await refreshTokenRepository.GetByTokenAsync(request.RefreshToken, cancellationToken);

        if (existing is null || !existing.IsActive)
            return Result.Failure<LoginResponse>(AppError.InvalidRefreshToken);

        // Revoga o token atual (rotação de tokens)
        existing.Revoke();
        refreshTokenRepository.Update(existing);

        var user = await userRepository.GetByIdAsync(existing.UserId, cancellationToken);
        if (user is null || !user.IsActive)
            return Result.Failure<LoginResponse>(AppError.UserInactive);

        return await IssueTokenPairAsync(user, cancellationToken);
    }

    // ── Logout ────────────────────────────────────────────────────────────

    public async Task<Result> LogoutAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await refreshTokenRepository.RevokeAllUserTokensAsync(userId, cancellationToken);
        return Result.Success();
    }

    // ── Private ───────────────────────────────────────────────────────────

    private async Task<Result<LoginResponse>> IssueTokenPairAsync(User user, CancellationToken cancellationToken)
    {
        var accessToken        = jwtService.GenerateAccessToken(user);
        var refreshTokenValue  = jwtService.GenerateRefreshToken();
        var refreshExpiresAt   = DateTime.UtcNow.AddDays(RefreshTokenExpirationDays);

        var refreshToken = RefreshToken.Create(user.Id, refreshTokenValue, refreshExpiresAt);
        await refreshTokenRepository.AddAsync(refreshToken, cancellationToken);
        await refreshTokenRepository.SaveChangesAsync(cancellationToken);

        return Result.Success(new LoginResponse(
            AccessToken:  accessToken,
            RefreshToken: refreshTokenValue,
            ExpiresIn:    AccessTokenExpirationSeconds));
    }
}
