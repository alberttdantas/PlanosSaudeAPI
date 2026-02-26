using MediatR;
using PlanosSaude.Domain.Enums;
using PlanosSaude.Domain.Interfaces;

namespace PlanosSaude.Application.Funcionalidades.Contratacoes.Commands.CancelarContratacao;

public class CancelarContratacaoCommandHandler : IRequestHandler<CancelarContratacaoCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public CancelarContratacaoCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(CancelarContratacaoCommand request, CancellationToken cancellationToken)
    {
        var contratacao = await _unitOfWork.Contratacoes.ObterPorIdAsync(request.Id);
        if (contratacao is null)
            throw new KeyNotFoundException("Contratação não encontrada.");

        if (contratacao.Status != StatusContratacao.Ativo)
            throw new InvalidOperationException("Apenas contratações com status Ativo podem ser canceladas.");

        contratacao.Cancelar();
        _unitOfWork.Contratacoes.Atualizar(contratacao);
        await _unitOfWork.SalvarAlteracoesAsync();
    }
}