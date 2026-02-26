using FluentValidation;

namespace PlanosSaude.Application.Funcionalidades.Beneficiarios.Commands.CriarBeneficiario;

public class CriarBeneficiarioCommandValidator : AbstractValidator<CriarBeneficiarioCommand>
{
    public CriarBeneficiarioCommandValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("Nome é obrigatório.");

        RuleFor(x => x.Cpf)
            .NotEmpty().WithMessage("CPF é obrigatório.");

        RuleFor(x => x.DataNascimento)
            .NotEmpty().WithMessage("Data de nascimento é obrigatória.")
            .LessThan(DateTime.UtcNow).WithMessage("Data de nascimento inválida.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("E-mail é obrigatório.")
            .EmailAddress().WithMessage("E-mail inválido.");

        RuleFor(x => x.Telefone)
            .NotEmpty().WithMessage("Telefone é obrigatório.");
    }
}
