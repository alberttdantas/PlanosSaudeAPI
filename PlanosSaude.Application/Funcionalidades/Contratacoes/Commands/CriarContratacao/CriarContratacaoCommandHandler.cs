using AutoMapper;
using MediatR;
using PlanosSaude.Domain.Entidades;
using PlanosSaude.Domain.Interfaces;

namespace PlanosSaude.Application.Funcionalidades.Contratacoes.Commands.CriarContratacao;

public class CriarContratacaoCommandHandler : IRequestHandler<CriarContratacaoCommand, ContratacaoDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CriarContratacaoCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ContratacaoDto> Handle(CriarContratacaoCommand request, CancellationToken cancellationToken)
    {
        var beneficiario = await _unitOfWork.Beneficiarios.ObterPorIdAsync(request.BeneficiarioId);
        if (beneficiario is null)
            throw new KeyNotFoundException("Beneficiário não encontrado.");

        if (!beneficiario.Ativo)
            throw new InvalidOperationException("Beneficiário inativo não pode contratar planos.");

        var idade = DateTime.UtcNow.Year - beneficiario.DataNascimento.Year;
        if (beneficiario.DataNascimento.Date > DateTime.UtcNow.AddYears(-idade)) idade--;
        if (idade < 18)
            throw new InvalidOperationException("Beneficiário deve ter pelo menos 18 anos.");

        var temAtiva = await _unitOfWork.Contratacoes.PossuiContratacaoAtivaAsync(request.BeneficiarioId);
        if (temAtiva)
            throw new InvalidOperationException("Beneficiário já possui uma contratação ativa.");

        if (request.DataInicio.Date < DateTime.UtcNow.Date)
            throw new InvalidOperationException("A data de início não pode ser no passado.");

        var plano = await _unitOfWork.Planos.ObterPorIdAsync(request.PlanoId);
        if (plano is null)
            throw new KeyNotFoundException("Plano não encontrado.");

        var contratacao = new Contratacao(request.BeneficiarioId, request.PlanoId, request.DataInicio);
        await _unitOfWork.Contratacoes.AdicionarAsync(contratacao);
        await _unitOfWork.SalvarAlteracoesAsync();

        var dto = _mapper.Map<ContratacaoDto>(contratacao);
        return dto with { NomeBeneficiario = beneficiario.Nome, NomePlano = plano.Nome };
    }
}
