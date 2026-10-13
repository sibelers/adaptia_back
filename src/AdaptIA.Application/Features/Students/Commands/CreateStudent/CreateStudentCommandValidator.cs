using FluentValidation;

namespace AdaptIA.Application.Features.Students.Commands.CreateStudent;

public sealed class CreateStudentCommandValidator : AbstractValidator<CreateStudentCommand>
{
    public CreateStudentCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("O nome do aluno é obrigatório.")
            .MaximumLength(200).WithMessage("O nome deve ter no máximo 200 caracteres.");

        RuleFor(x => x.SchoolId)
            .NotEmpty().WithMessage("O ID da escola é obrigatório.");

        RuleFor(x => x.AcademicYear)
            .NotEmpty().WithMessage("O ano letivo é obrigatório.")
            .MaximumLength(50).WithMessage("O ano letivo deve ter no máximo 50 caracteres.");

        When(x => x.BirthDate.HasValue, () =>
        {
            RuleFor(x => x.BirthDate!.Value)
                .LessThan(DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage("A data de nascimento deve ser anterior à data atual.");
        });

        When(x => !string.IsNullOrWhiteSpace(x.GuardianEmail), () =>
        {
            RuleFor(x => x.GuardianEmail)
                .EmailAddress().WithMessage("Formato de e-mail do responsável inválido.");
        });
    }
}
