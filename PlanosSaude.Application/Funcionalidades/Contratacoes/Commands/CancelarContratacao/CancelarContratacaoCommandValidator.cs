using FluentValidation;

namespace PlanosSaude.Application.Funcionalidades.Contratacoes.Commands.CancelarContratacao;

public class CancelarContratacaoCommandValidator : AbstractValidator<CancelarContratacaoCommand>
{
    public CancelarContratacaoCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Id é obrigatório.");
    }
}