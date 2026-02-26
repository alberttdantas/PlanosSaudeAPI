using AutoMapper;
using MediatR;
using PlanosSaude.Domain.Entidades;
using PlanosSaude.Domain.Interfaces;

namespace PlanosSaude.Application.Funcionalidades.Planos.Commands.CriarPlano;

public class CriarPlanoCommandHandler : IRequestHandler<CriarPlanoCommand, PlanoDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CriarPlanoCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PlanoDto> Handle(CriarPlanoCommand request, CancellationToken cancellationToken)
    {
        var codigoExiste = await _unitOfWork.Planos.ObterPorCodigoAsync(request.Codigo);
        if (codigoExiste is not null)
            throw new InvalidOperationException($"Já existe um plano com o código '{request.Codigo}'.");

        if (request.CustoMensal <= 0)
            throw new InvalidOperationException("O custo mensal deve ser maior que zero.");

        var plano = new Plano(request.Nome, request.Codigo.ToUpper().Trim(), request.CustoMensal, request.Cobertura);

        await _unitOfWork.Planos.AdicionarAsync(plano);
        await _unitOfWork.SalvarAlteracoesAsync();

        return _mapper.Map<PlanoDto>(plano);
    }
}