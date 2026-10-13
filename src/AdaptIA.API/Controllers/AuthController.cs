using System.Security.Claims;
using AdaptIA.Application.DTOs.Auth;
using AdaptIA.Application.Interfaces.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdaptIA.API.Controllers;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public sealed class AuthController(
    IAuthService authService,
    IValidator<LoginRequest> loginValidator,
    IValidator<RefreshTokenRequest> refreshTokenValidator) : ControllerBase
{
    /// <summary>Realiza login e retorna par de tokens JWT.</summary>
    /// <response code="200">Login bem-sucedido. Retorna AccessToken e RefreshToken.</response>
    /// <response code="400">Requisição inválida (validação).</response>
    /// <response code="401">Credenciais inválidas ou usuário inativo.</response>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await loginValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(new
            {
                errors = validation.Errors.Select(e => new
                {
                    field   = e.PropertyName,
                    message = e.ErrorMessage
                })
            });

        var result = await authService.LoginAsync(request, cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value)
            : Unauthorized(new { result.Error.Code, result.Error.Description });
    }

    /// <summary>Renova o AccessToken usando um RefreshToken válido.</summary>
    /// <response code="200">Tokens renovados com sucesso.</response>
    /// <response code="400">Requisição inválida.</response>
    /// <response code="401">RefreshToken inválido ou expirado.</response>
    [HttpPost("refresh")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Refresh(
        [FromBody] RefreshTokenRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await refreshTokenValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(new
            {
                errors = validation.Errors.Select(e => new
                {
                    field   = e.PropertyName,
                    message = e.ErrorMessage
                })
            });

        var result = await authService.RefreshTokenAsync(request, cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value)
            : Unauthorized(new { result.Error.Code, result.Error.Description });
    }

    /// <summary>Realiza logout invalidando os tokens do usuário autenticado.</summary>
    /// <response code="204">Logout realizado com sucesso.</response>
    /// <response code="401">Usuário não autenticado.</response>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                       ?? User.FindFirstValue("sub");

        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        await authService.LogoutAsync(userId, cancellationToken);
        return NoContent();
    }
}
