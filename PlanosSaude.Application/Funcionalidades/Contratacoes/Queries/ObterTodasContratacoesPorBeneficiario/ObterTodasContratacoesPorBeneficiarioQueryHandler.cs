using AutoMapper;
using MediatR;
using PlanosSaude.Domain.Interfaces;

namespace PlanosSaude.Application.Funcionalidades.Contratacoes.Queries.ObterTodasContratacoesPorBeneficiario;

public class ObterTodasContratacoesPorBeneficiarioQueryHandler : IRequestHandler<ObterTodasContratacoesPorBeneficiarioQuery, IEnumerable<ContratacaoDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ObterTodasContratacoesPorBeneficiarioQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ContratacaoDto>> Handle(ObterTodasContratacoesPorBeneficiarioQuery request, CancellationToken cancellationToken)
    {
        var beneficiario = await _unitOfWork.Beneficiarios.ObterPorIdAsync(request.BeneficiarioId);
        if (beneficiario is null)
            throw new KeyNotFoundException("Beneficiário não encontrado.");

        var contratacoes = await _unitOfWork.Contratacoes.ObterTodosBeneficiariosAsync(request.BeneficiarioId);

        var resultado = new List<ContratacaoDto>();
        foreach (var c in contratacoes)
        {
            var plano = await _unitOfWork.Planos.ObterPorIdAsync(c.PlanoId);
            var dto = _mapper.Map<ContratacaoDto>(c);
            resultado.Add(dto with { NomeBeneficiario = beneficiario.Nome, NomePlano = plano?.Nome ?? string.Empty });
        }

        return resultado;
    }
}