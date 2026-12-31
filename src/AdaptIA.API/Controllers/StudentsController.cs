using System.Security.Claims;
using AdaptIA.Application.Features.Students.Commands.CreateStudent;
using AdaptIA.Application.Features.Students.Commands.UpdateStudent;
using AdaptIA.Application.Features.Students.Commands.UpdateStudentProfile;
using AdaptIA.Application.Features.Students.DTOs;
using AdaptIA.Application.Features.Students.Queries.GetStudentById;
using AdaptIA.Application.Features.Students.Queries.ListStudents;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdaptIA.API.Controllers;

[ApiController]
[Route("api/students")]
[Produces("application/json")]
[Authorize]
public sealed class StudentsController(ISender sender) : ControllerBase
{
    /// <summary>Cadastra um novo Aluno na escola do usuário logado.</summary>
    /// <response code="201">Aluno cadastrado com sucesso.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="403">Acesso negado. Apenas administradores escolares, professores e administradores de sistema podem cadastrar alunos.</response>
    [HttpPost]
    [Authorize(Roles = "SchoolAdmin,Teacher,SystemAdmin")]
    [ProducesResponseType(typeof(CreateStudentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create(
        [FromBody] CreateStudentCommand command,
        CancellationToken cancellationToken)
    {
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
                Application.Common.AppErrorType.NotFound => NotFound(new { result.Error.Code, result.Error.Description }),
                _ => BadRequest(new { result.Error.Code, result.Error.Description })
            };
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Value.StudentId },
            result.Value);
    }

    /// <summary>Atualiza os dados cadastrais básicos de um aluno (nome, ano letivo, data de nascimento).</summary>
    /// <response code="200">Aluno atualizado com sucesso.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="403">Acesso negado.</response>
    /// <response code="404">Aluno não encontrado.</response>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "SchoolAdmin,SystemAdmin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateStudentCommand command,
        CancellationToken cancellationToken)
    {
        if (id != command.StudentId)
            return BadRequest(new { code = "BadRequest", description = "O ID da URL difere do ID da requisição." });

        var result = await sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.Type switch
            {
                Application.Common.AppErrorType.NotFound => NotFound(new { result.Error.Code, result.Error.Description }),
                _ => BadRequest(new { result.Error.Code, result.Error.Description })
            };
        }

        return Ok(new { message = "Dados básicos do aluno atualizados com sucesso." });
    }

    /// <summary>Atualiza o perfil consolidado do aluno (familiar e escolar: CID, hiperfocos, neurodivergência observada, acomodações).</summary>
    /// <response code="200">Perfil do aluno atualizado com sucesso.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="403">Acesso negado.</response>
    /// <response code="404">Aluno não encontrado.</response>
    [HttpPut("{id:guid}/profile")]
    [Authorize(Roles = "SchoolAdmin,Teacher,SystemAdmin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProfile(
        Guid id,
        [FromBody] UpdateStudentProfileCommand command,
        CancellationToken cancellationToken)
    {
        if (id != command.StudentId)
            return BadRequest(new { code = "BadRequest", description = "O ID da URL difere do ID da requisição." });

        // Valida se o aluno pertence à mesma escola do usuário logado
        var studentCheck = await sender.Send(new GetStudentByIdQuery(id), cancellationToken);
        if (studentCheck.IsFailure)
            return NotFound(new { studentCheck.Error.Code, studentCheck.Error.Description });

        var userSchoolId = GetUserSchoolId();
        if (userSchoolId.HasValue && !User.IsInRole("SystemAdmin") && studentCheck.Value.SchoolId != userSchoolId.Value)
            return Forbid();

        var result = await sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.Type switch
            {
                Application.Common.AppErrorType.NotFound => NotFound(new { result.Error.Code, result.Error.Description }),
                _ => BadRequest(new { result.Error.Code, result.Error.Description })
            };
        }

        return Ok(new { message = "Perfil do aluno atualizado com sucesso." });
    }

    /// <summary>Busca os detalhes completos de um aluno e seu perfil consolidado pelo ID (Dapper).</summary>
    /// <response code="200">Aluno e perfil encontrados.</response>
    /// <response code="403">Acesso negado (aluno de outra escola).</response>
    /// <response code="404">Aluno não encontrado.</response>
    [HttpGet("{id:guid}")]
    [Authorize(Roles = "SchoolAdmin,Teacher,SystemAdmin")]
    [ProducesResponseType(typeof(StudentDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetStudentByIdQuery(id), cancellationToken);

        if (result.IsFailure)
            return NotFound(new { result.Error.Code, result.Error.Description });

        var userSchoolId = GetUserSchoolId();
        if (userSchoolId.HasValue && !User.IsInRole("SystemAdmin") && result.Value.SchoolId != userSchoolId.Value)
            return Forbid();

        return Ok(result.Value);
    }

    /// <summary>Lista todos os alunos da escola do usuário logado, com filtros opcionais por ano letivo (Dapper).</summary>
    /// <response code="200">Lista de alunos.</response>
    /// <response code="403">Acesso negado.</response>
    [HttpGet]
    [Authorize(Roles = "SchoolAdmin,Teacher,SystemAdmin")]
    [ProducesResponseType(typeof(IEnumerable<StudentSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> List(
        [FromQuery] string? academicYear = null,
        [FromQuery] bool onlyActive = true,
        CancellationToken cancellationToken = default)
    {
        var schoolId = GetUserSchoolId();

        if (!schoolId.HasValue && !User.IsInRole("SystemAdmin"))
            return Forbid();

        var result = await sender.Send(
            new ListStudentsQuery(schoolId ?? Guid.Empty, academicYear, onlyActive),
            cancellationToken);

        return Ok(result.Value);
    }

    private Guid? GetUserSchoolId()
    {
        var claim = User.FindFirstValue("school_id");
        return Guid.TryParse(claim, out var schoolId) ? schoolId : null;
    }
}
