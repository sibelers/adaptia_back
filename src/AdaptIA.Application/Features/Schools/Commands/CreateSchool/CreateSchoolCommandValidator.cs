using FluentValidation;

namespace AdaptIA.Application.Features.Schools.Commands.CreateSchool;

public sealed class CreateSchoolCommandValidator : AbstractValidator<CreateSchoolCommand>
{
    public CreateSchoolCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("O nome da escola é obrigatório.")
            .MaximumLength(200).WithMessage("O nome da escola deve ter no máximo 200 caracteres.");

        RuleFor(x => x.Cnpj)
            .NotEmpty().WithMessage("O CNPJ é obrigatório.")
            .MaximumLength(18).WithMessage("O CNPJ deve ter no máximo 18 caracteres.");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("O endereço é obrigatório.")
            .MaximumLength(300).WithMessage("O endereço deve ter no máximo 300 caracteres.");

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("A cidade é obrigatória.")
            .MaximumLength(100).WithMessage("A cidade deve ter no máximo 100 caracteres.");

        RuleFor(x => x.State)
            .NotEmpty().WithMessage("O estado é obrigatório.")
            .Length(2).WithMessage("O estado deve ter exatamente 2 caracteres (ex: SP).");

        RuleFor(x => x.AdminName)
            .NotEmpty().WithMessage("O nome do administrador é obrigatório.")
            .MaximumLength(200).WithMessage("O nome do administrador deve ter no máximo 200 caracteres.");

        RuleFor(x => x.AdminEmail)
            .NotEmpty().WithMessage("O e-mail do administrador é obrigatório.")
            .EmailAddress().WithMessage("Formato de e-mail inválido.")
            .MaximumLength(256).WithMessage("O e-mail deve ter no máximo 256 caracteres.");

        RuleFor(x => x.AdminCpf)
            .NotEmpty().WithMessage("O CPF do administrador é obrigatório.")
            .Must(BeAValidCpfLength).WithMessage("O CPF do administrador deve possuir 11 dígitos numéricos.");

        RuleFor(x => x.AdminPassword)
            .NotEmpty().WithMessage("A senha do administrador é obrigatória.")
            .MinimumLength(6).WithMessage("A senha deve ter no mínimo 6 caracteres.");
    }

    private static bool BeAValidCpfLength(string cpf) =>
        !string.IsNullOrWhiteSpace(cpf) && cpf.Where(char.IsDigit).Count() == 11;
}
