namespace AdaptIA.Application.DTOs.Auth;

public sealed record LoginResponse(
    string AccessToken,
    string RefreshToken,
    int    ExpiresIn,
    string TokenType = "Bearer");
