using AutoMapper;
using MediatR;
using PlanosSaude.Domain.Interfaces;

namespace PlanosSaude.Application.Funcionalidades.Planos.Queries.ObterPlanoPorId;

public class ObterPlanoPorIdQueryHandler : IRequestHandler<ObterPlanoPorIdQuery, PlanoDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ObterPlanoPorIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PlanoDto> Handle(ObterPlanoPorIdQuery request, CancellationToken cancellationToken)
    {
        var plano = await _unitOfWork.Planos.ObterPorIdAsync(request.Id);
        if (plano is null)
            throw new KeyNotFoundException("Plano não encontrado.");

        return _mapper.Map<PlanoDto>(plano);
    }
}