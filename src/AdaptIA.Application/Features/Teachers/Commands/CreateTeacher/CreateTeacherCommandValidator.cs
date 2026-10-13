using FluentValidation;

namespace AdaptIA.Application.Features.Teachers.Commands.CreateTeacher;

public sealed class CreateTeacherCommandValidator : AbstractValidator<CreateTeacherCommand>
{
    public CreateTeacherCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("O nome completo do professor é obrigatório.")
            .MaximumLength(200).WithMessage("O nome deve ter no máximo 200 caracteres.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("O e-mail é obrigatório.")
            .EmailAddress().WithMessage("Formato de e-mail inválido.")
            .MaximumLength(256).WithMessage("O e-mail deve ter no máximo 256 caracteres.");

        RuleFor(x => x.Cpf)
            .NotEmpty().WithMessage("O CPF é obrigatório.")
            .Must(BeAValidCpfLength).WithMessage("O CPF deve possuir 11 dígitos numéricos.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("A senha é obrigatória.")
            .MinimumLength(6).WithMessage("A senha deve ter no mínimo 6 caracteres.");

        RuleFor(x => x.SchoolId)
            .NotEmpty().WithMessage("O ID da escola é obrigatório.");

        RuleFor(x => x.Subjects)
            .NotNull().WithMessage("A lista de matérias não pode ser nula.")
            .Must(x => x.Count > 0).WithMessage("Informe ao menos uma matéria para o professor.");

        RuleFor(x => x.AcademicYears)
            .NotNull().WithMessage("A lista de anos letivos não pode ser nula.")
            .Must(x => x.Count > 0).WithMessage("Informe ao menos um ano letivo para o professor.");
    }

    private static bool BeAValidCpfLength(string cpf) =>
        !string.IsNullOrWhiteSpace(cpf) && cpf.Where(char.IsDigit).Count() == 11;
}
