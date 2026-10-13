using System.Security.Claims;
using AdaptIA.Application.Features.Teachers.Commands.CreateTeacher;
using AdaptIA.Application.Features.Teachers.Commands.UpdateTeacher;
using AdaptIA.Application.Features.Teachers.DTOs;
using AdaptIA.Application.Features.Teachers.Queries.GetTeacherById;
using AdaptIA.Application.Features.Teachers.Queries.ListTeachers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdaptIA.API.Controllers;

[ApiController]
[Route("api/teachers")]
[Produces("application/json")]
[Authorize]
public sealed class TeachersController(ISender sender) : ControllerBase
{
    /// <summary>Cadastra um novo Professor na escola do SchoolAdmin logado.</summary>
    /// <response code="201">Professor cadastrado com sucesso.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="403">Acesso negado. Apenas administradores podem cadastrar professores.</response>
    /// <response code="409">Conflito (E-mail ou CPF já cadastrados).</response>
    [HttpPost]
    [Authorize(Roles = "SchoolAdmin,SystemAdmin")]
    [ProducesResponseType(typeof(CreateTeacherResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] CreateTeacherCommand command,
        CancellationToken cancellationToken)
    {
        // Se for SchoolAdmin, vincula obrigatoriamente à escola do admin logado
        var userSchoolId = GetUserSchoolId();
        if (userSchoolId.HasValue && !User.IsInRole("SystemAdmin"))
        {
            command = command with { SchoolId = userSchoolId.Value };
        }

        var result = await sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.Type switch
            {
                Application.Common.AppErrorType.Conflict => Conflict(new { result.Error.Code, result.Error.Description }),
                Application.Common.AppErrorType.NotFound => NotFound(new { result.Error.Code, result.Error.Description }),
                _ => BadRequest(new { result.Error.Code, result.Error.Description })
            };
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Value.TeacherUserId },
            result.Value);
    }

    /// <summary>Atualiza o cadastro de um Professor (nome, e-mail, CPF, matérias e anos letivos).</summary>
    /// <response code="200">Professor atualizado com sucesso.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="403">Acesso negado.</response>
    /// <response code="404">Professor não encontrado.</response>
    /// <response code="409">Conflito de e-mail ou CPF.</response>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "SchoolAdmin,SystemAdmin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateTeacherCommand command,
        CancellationToken cancellationToken)
    {
        if (id != command.TeacherUserId)
            return BadRequest(new { code = "BadRequest", description = "O ID da URL difere do ID da requisição." });

        var result = await sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.Type switch
            {
                Application.Common.AppErrorType.Conflict => Conflict(new { result.Error.Code, result.Error.Description }),
                Application.Common.AppErrorType.NotFound => NotFound(new { result.Error.Code, result.Error.Description }),
                _ => BadRequest(new { result.Error.Code, result.Error.Description })
            };
        }

        return Ok(new { message = "Professor atualizado com sucesso." });
    }

    /// <summary>Busca os detalhes de um professor pelo ID (Professores podem acessar apenas o próprio perfil; Admins acessam qualquer um).</summary>
    /// <response code="200">Professor encontrado.</response>
    /// <response code="403">Acesso negado (Tentativa de ver o perfil de outro professor).</response>
    /// <response code="404">Professor não encontrado.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TeacherDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var currentUserId = GetUserId();

        // Se for perfil de Professor, só pode ver seu próprio cadastro
        if (User.IsInRole("Teacher") && currentUserId != id)
            return Forbid();

        var result = await sender.Send(new GetTeacherByIdQuery(id), cancellationToken);

        if (result.IsFailure)
            return NotFound(new { result.Error.Code, result.Error.Description });

        // Se for SchoolAdmin, garante que o professor pertence à sua escola
        var userSchoolId = GetUserSchoolId();
        if (userSchoolId.HasValue && !User.IsInRole("SystemAdmin") && result.Value.SchoolId != userSchoolId.Value)
            return Forbid();

        return Ok(result.Value);
    }

    /// <summary>Lista todos os professores da escola do administrador logado.</summary>
    /// <response code="200">Lista de professores.</response>
    /// <response code="403">Acesso negado. Apenas administradores podem listar professores.</response>
    [HttpGet]
    [Authorize(Roles = "SchoolAdmin,SystemAdmin")]
    [ProducesResponseType(typeof(IEnumerable<TeacherDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> List(
        [FromQuery] bool onlyActive = true,
        CancellationToken cancellationToken = default)
    {
        var schoolId = GetUserSchoolId();

        if (!schoolId.HasValue && !User.IsInRole("SystemAdmin"))
            return Forbid();

        var result = await sender.Send(new ListTeachersQuery(schoolId ?? Guid.Empty, onlyActive), cancellationToken);
        return Ok(result.Value);
    }

    private Guid? GetUserSchoolId()
    {
        var claim = User.FindFirstValue("school_id");
        return Guid.TryParse(claim, out var schoolId) ? schoolId : null;
    }

    private Guid? GetUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(claim, out var userId) ? userId : null;
    }
}
