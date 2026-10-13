using FluentValidation;

namespace AdaptIA.Application.Features.Students.Commands.UpdateStudent;

public sealed class UpdateStudentCommandValidator : AbstractValidator<UpdateStudentCommand>
{
    public UpdateStudentCommandValidator()
    {
        RuleFor(x => x.StudentId)
            .NotEmpty().WithMessage("O ID do aluno é obrigatório.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("O nome do aluno é obrigatório.")
            .MaximumLength(200).WithMessage("O nome deve ter no máximo 200 caracteres.");

        RuleFor(x => x.AcademicYear)
            .NotEmpty().WithMessage("O ano letivo é obrigatório.")
            .MaximumLength(50).WithMessage("O ano letivo deve ter no máximo 50 caracteres.");

        When(x => x.BirthDate.HasValue, () =>
        {
            RuleFor(x => x.BirthDate!.Value)
                .LessThan(DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage("A data de nascimento deve ser anterior à data atual.");
        });
    }
}
