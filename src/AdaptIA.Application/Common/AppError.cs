namespace AdaptIA.Application.Common;

public enum AppErrorType
{
    Failure,
    Validation,
    NotFound,
    Conflict,
    Unauthorized
}

public sealed record AppError(string Code, string Description, AppErrorType Type = AppErrorType.Failure)
{
    public static readonly AppError None = new(string.Empty, string.Empty);

    // ── Auth ──────────────────────────────────────────────────────────────
    public static readonly AppError InvalidCredentials =
        new("Auth.InvalidCredentials", "E-mail ou senha inválidos.", AppErrorType.Unauthorized);

    public static readonly AppError UserInactive =
        new("Auth.UserInactive", "Usuário inativo. Entre em contato com o administrador.", AppErrorType.Unauthorized);

    public static readonly AppError InvalidRefreshToken =
        new("Auth.InvalidRefreshToken", "Refresh token inválido ou expirado.", AppErrorType.Unauthorized);

    // ── Generic ───────────────────────────────────────────────────────────
    public static AppError NotFound(string entity, string id) =>
        new($"{entity}.NotFound", $"{entity} com id '{id}' não encontrado(a).", AppErrorType.NotFound);

    public static AppError Conflict(string message) =>
        new("Conflict", message, AppErrorType.Conflict);

    public static AppError Validation(string field, string message) =>
        new($"Validation.{field}", message, AppErrorType.Validation);
}
