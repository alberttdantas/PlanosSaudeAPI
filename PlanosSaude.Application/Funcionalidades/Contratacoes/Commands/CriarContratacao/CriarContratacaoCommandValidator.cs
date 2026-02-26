using FluentValidation;

namespace PlanosSaude.Application.Funcionalidades.Contratacoes.Commands.CriarContratacao;

public class CriarContratacaoCommandValidator : AbstractValidator<CriarContratacaoCommand>
{
    public CriarContratacaoCommandValidator()
    {
        RuleFor(x => x.BeneficiarioId).NotEmpty().WithMessage("BeneficiárioId é obrigatório.");
        RuleFor(x => x.PlanoId).NotEmpty().WithMessage("PlanoId é obrigatório.");
        RuleFor(x => x.DataInicio).NotEmpty().WithMessage("Data de início é obrigatória.");
    }
}
