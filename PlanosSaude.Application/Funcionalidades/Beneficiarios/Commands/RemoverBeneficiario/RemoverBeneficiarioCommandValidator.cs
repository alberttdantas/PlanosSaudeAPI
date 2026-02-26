using FluentValidation;

namespace PlanosSaude.Application.Funcionalidades.Beneficiarios.Commands.RemoverBeneficiario;

public class RemoverBeneficiarioCommandValidator : AbstractValidator<RemoverBeneficiarioCommand>
{
    public RemoverBeneficiarioCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Id é obrigatório.");
    }
}
