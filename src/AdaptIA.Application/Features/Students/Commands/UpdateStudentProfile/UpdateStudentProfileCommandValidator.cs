using FluentValidation;

namespace AdaptIA.Application.Features.Students.Commands.UpdateStudentProfile;

public sealed class UpdateStudentProfileCommandValidator : AbstractValidator<UpdateStudentProfileCommand>
{
    public UpdateStudentProfileCommandValidator()
    {
        RuleFor(x => x.StudentId)
            .NotEmpty().WithMessage("O ID do aluno é obrigatório.");

        When(x => !string.IsNullOrWhiteSpace(x.GuardianEmail), () =>
        {
            RuleFor(x => x.GuardianEmail)
                .EmailAddress().WithMessage("Formato de e-mail do responsável inválido.");
        });

        When(x => !string.IsNullOrWhiteSpace(x.Cid), () =>
        {
            RuleFor(x => x.Cid)
                .MaximumLength(20).WithMessage("O CID deve ter no máximo 20 caracteres.");
        });
    }
}
