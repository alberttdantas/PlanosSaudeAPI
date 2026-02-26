using FluentValidation;

namespace PlanosSaude.Application.Funcionalidades.Planos.Commands.CriarPlano;

public class CriarPlanoCommandValidator : AbstractValidator<CriarPlanoCommand>
{
    public CriarPlanoCommandValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().WithMessage("Nome é obrigatório.");

        RuleFor(x => x.Codigo).NotEmpty().WithMessage("Código é obrigatório.");

        RuleFor(x => x.CustoMensal).GreaterThan(0).WithMessage("Custo mensal deve ser maior que zero.");

        RuleFor(x => x.Cobertura).IsInEnum().WithMessage("Cobertura inválida.");
    }
}
