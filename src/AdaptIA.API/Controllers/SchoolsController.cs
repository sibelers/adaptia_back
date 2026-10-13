using AdaptIA.Application.Features.Schools.Commands.CreateSchool;
using AdaptIA.Application.Features.Schools.Queries.DTOs;
using AdaptIA.Application.Features.Schools.Queries.GetSchoolById;
using AdaptIA.Application.Features.Schools.Queries.ListSchools;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdaptIA.API.Controllers;

[ApiController]
[Route("api/schools")]
[Produces("application/json")]
[Authorize]
public sealed class SchoolsController(ISender sender) : ControllerBase
{
    /// <summary>Cadastra uma nova Escola e seu primeiro usuário Administrador (SchoolAdmin).</summary>
    /// <response code="201">Escola criada com sucesso.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="409">Conflito (CNPJ ou E-mail já cadastrado).</response>
    [HttpPost]
    [Authorize(Roles = "SystemAdmin")]
    [ProducesResponseType(typeof(CreateSchoolResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] CreateSchoolCommand command,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.Type switch
            {
                Application.Common.AppErrorType.Conflict => Conflict(new { result.Error.Code, result.Error.Description }),
                Application.Common.AppErrorType.Validation => BadRequest(new { result.Error.Code, result.Error.Description }),
                _ => BadRequest(new { result.Error.Code, result.Error.Description })
            };
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Value.SchoolId },
            result.Value);
    }

    /// <summary>Busca os detalhes de uma escola pelo ID (via Dapper).</summary>
    /// <response code="200">Escola encontrada.</response>
    /// <response code="404">Escola não encontrada.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(SchoolDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetSchoolByIdQuery(id), cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value)
            : NotFound(new { result.Error.Code, result.Error.Description });
    }

    /// <summary>Lista todas as escolas ativas (via Dapper).</summary>
    /// <response code="200">Lista de escolas.</response>
    [HttpGet]
    [Authorize(Roles = "SystemAdmin")]
    [ProducesResponseType(typeof(IEnumerable<SchoolDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> List(
        [FromQuery] bool onlyActive = true,
        CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(new ListSchoolsQuery(onlyActive), cancellationToken);
        return Ok(result.Value);
    }
}
