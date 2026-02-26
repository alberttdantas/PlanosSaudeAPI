using FluentValidation;

namespace PlanosSaude.Application.Funcionalidades.Beneficiarios.Commands.AtualizarBeneficiario;

public class AtualizarBeneficiarioCommandValidator : AbstractValidator<AtualizarBeneficiarioCommand>
{
    public AtualizarBeneficiarioCommandValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().WithMessage("Nome é obrigatório.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("E-mail é obrigatório.")
            .EmailAddress().WithMessage("E-mail inválido.");

        RuleFor(x => x.Telefone).NotEmpty().WithMessage("Telefone é obrigatório.");
    }
}
