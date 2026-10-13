using System.Net;
using System.Text.Json;

namespace AdaptIA.API.Middlewares;

/// <summary>
/// Middleware global de tratamento de exceções não esperadas.
/// Retorna respostas no formato RFC 7807 (Problem Details).
/// Erros de negócio são tratados via Result Pattern — não chegam aqui.
/// </summary>
public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Exceção não tratada: {Message}", ex.Message);
            await HandleAsync(context, ex);
        }
    }

    private static async Task HandleAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/problem+json";

        var (status, title, detail) = exception switch
        {
            ArgumentNullException e  => (HttpStatusCode.BadRequest, "Argumento nulo.", e.Message),
            ArgumentException e      => (HttpStatusCode.BadRequest, "Argumento inválido.", e.Message),
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "Não autorizado.", "Acesso negado."),
            _                        => (HttpStatusCode.InternalServerError, "Erro interno.", "Ocorreu um erro inesperado.")
        };

        context.Response.StatusCode = (int)status;

        var problem = new
        {
            type     = $"https://tools.ietf.org/html/rfc7231#section-6.{(int)status}",
            title,
            status   = (int)status,
            detail,
            instance = context.Request.Path.Value
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(problem, JsonOptions));
    }
}
