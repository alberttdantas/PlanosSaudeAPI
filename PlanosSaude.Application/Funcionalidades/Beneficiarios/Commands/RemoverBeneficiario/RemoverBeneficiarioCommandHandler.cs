using MediatR;
using PlanosSaude.Domain.Interfaces;

namespace PlanosSaude.Application.Funcionalidades.Beneficiarios.Commands.RemoverBeneficiario;

public class RemoverBeneficiarioCommandHandler : IRequestHandler<RemoverBeneficiarioCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public RemoverBeneficiarioCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(RemoverBeneficiarioCommand request, CancellationToken cancellationToken)
    {
        var beneficiario = await _unitOfWork.Beneficiarios.ObterPorIdAsync(request.Id);
        if (beneficiario is null)
            throw new KeyNotFoundException("Beneficiário não encontrado.");

        var temContratacaoAtiva = await _unitOfWork.Contratacoes.PossuiContratacaoAtivaAsync(request.Id);
        if (temContratacaoAtiva)
            throw new InvalidOperationException("Não é possível remover um beneficiário com contratação ativa.");

        beneficiario.Inativar();
        _unitOfWork.Beneficiarios.Atualizar(beneficiario);
        await _unitOfWork.SalvarAlteracoesAsync();
    }
}